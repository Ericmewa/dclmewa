using System.Threading.Tasks;
using NCBA.DCL.Services;

namespace NCBA.DCL.Tests.TestHelpers;

public class FakeEmailService : IEmailService
{
    public Task SendDeferralSubmittedAsync(string toEmail, string userName, string deferralNumber, string customerName, int daysSought, string recipientRole) => Task.CompletedTask;
    public Task SendDeferralReminderAsync(string toEmail, string userName, string deferralNumber, string customerName) => Task.CompletedTask;
    public Task SendDeferralApprovalConfirmationAsync(string toEmail, string userName, string deferralNumber, string customerName, string? nextApproverName, bool isFinalApproval) => Task.CompletedTask;
    public Task SendDeferralReturnedToRmAsync(string toEmail, string userName, string deferralNumber, string customerName, string reworkComment, string returnedByName) => Task.CompletedTask;
    public Task SendDeferralReturnConfirmationAsync(string toEmail, string userName, string deferralNumber, string customerName, string reworkComment) => Task.CompletedTask;
    public Task SendDeferralRejectedToRmAsync(string toEmail, string userName, string deferralNumber, string customerName, string rejectionReason, string rejectedByName) => Task.CompletedTask;
    public Task SendDeferralRejectConfirmationAsync(string toEmail, string userName, string deferralNumber, string customerName, string rejectionReason) => Task.CompletedTask;
    public Task SendCheckerStatusChangedAsync(string toEmail, string userName, string dclNo, string status) => Task.CompletedTask;
    public Task SendExtensionApprovalRequestAsync(string toEmail, string userName, string deferralNumber, string requesterName) => Task.CompletedTask;
    public Task SendExtensionStatusUpdateAsync(string toEmail, string userName, string deferralNumber, string status) => Task.CompletedTask;
    public Task SendCheckerApprovedAsync(string toEmail, string userName, string checklistId, string dclNo, string checkerName) => Task.CompletedTask;
    public Task SendCheckerReturnedAsync(string toEmail, string userName, string checklistId, string dclNo, string checkerName) => Task.CompletedTask;
    public Task SendFirstApproverReplacedAsync(string toEmail, string userName, string deferralNumber, string customerName, string replacementName) => Task.CompletedTask;
    public Task SendFirstApproverAssignedAsync(string toEmail, string userName, string deferralNumber, string customerName, string replacedName) => Task.CompletedTask;
}
