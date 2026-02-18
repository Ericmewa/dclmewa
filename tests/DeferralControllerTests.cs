using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NCBA.DCL.Controllers;
using NCBA.DCL.Data;
using NCBA.DCL.Models;
using NCBA.DCL.Services;
using Xunit;
using NCBA.DCL.Tests.TestHelpers;

namespace NCBA.DCL.Tests
{
    public class DeferralControllerTests
    {
        private ApplicationDbContext CreateInMemoryContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task UpdateDeferral_PreservesApprovedApprovers_WhenApproverFlowUpdated()
        {
            var ctx = CreateInMemoryContext(Guid.NewGuid().ToString());
            var emailSvc = new FakeEmailService();
            var logger = new NullLogger<DeferralController>();

            // Seed users
            var u1 = new User { Id = Guid.NewGuid(), Name = "A1", Email = "a1@example.com" };
            var u2 = new User { Id = Guid.NewGuid(), Name = "A2", Email = "a2@example.com" };
            var u3 = new User { Id = Guid.NewGuid(), Name = "A3", Email = "a3@example.com" };
            ctx.Users.AddRange(u1, u2, u3);

            var def = new Deferral
            {
                Id = Guid.NewGuid(),
                DeferralNumber = "DEF-TEST-0001",
                Status = DeferralStatus.InReview,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };
            ctx.Deferrals.Add(def);

            // Add approvers: first two already approved
            var ap1 = new Approver { Id = Guid.NewGuid(), UserId = u1.Id, Name = u1.Name, Approved = true, ApprovedAt = DateTime.UtcNow.AddMinutes(-10), DeferralId = def.Id };
            var ap2 = new Approver { Id = Guid.NewGuid(), UserId = u2.Id, Name = u2.Name, Approved = true, ApprovedAt = DateTime.UtcNow.AddMinutes(-5), DeferralId = def.Id };
            var ap3 = new Approver { Id = Guid.NewGuid(), UserId = u3.Id, Name = u3.Name, Approved = false, DeferralId = def.Id };
            ctx.Approvers.AddRange(ap1, ap2, ap3);

            await ctx.SaveChangesAsync();

            var controller = new DeferralController(ctx, logger, emailSvc);

            // Prepare UpdateDeferralRequest that adds one new approver at end but keeps first two
            var newApproverUser = Guid.NewGuid();
            var patch = new UpdateDeferralRequest
            {
                ApproverFlow = new List<UpdateApproverRequest>
                {
                    new UpdateApproverRequest { User = u1.Id.ToString(), Name = u1.Name, Role = "Approver" },
                    new UpdateApproverRequest { User = u2.Id.ToString(), Name = u2.Name, Role = "Approver" },
                    new UpdateApproverRequest { User = u3.Id.ToString(), Name = u3.Name, Role = "Approver" },
                    new UpdateApproverRequest { User = newApproverUser.ToString(), Name = "New", Role = "Approver" }
                },
                Status = DeferralStatus.Pending,
                ResubmissionComments = "Resubmitting with extra approver"
            };

            var result = await controller.UpdateDeferral(def.Id, patch);

            // Reload from context
            var updated = await ctx.Deferrals.Include(d => d.Approvers).FirstOrDefaultAsync(d => d.Id == def.Id);
            Assert.NotNull(updated);

            var ordered = updated.Approvers.OrderBy(a => a.Id).ToList();

            // Ensure first two approvers remain approved
            Assert.Contains(ordered, a => a.UserId == u1.Id && a.Approved);
            Assert.Contains(ordered, a => a.UserId == u2.Id && a.Approved);

            // New approver (the last one) should not be approved
            Assert.Contains(ordered, a => a.Name == "New" && a.Approved == false);
        }
    }
}
