using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PIA_Portal.Pages.ViewModels
{
    public class AssignTaskViewModel
    {
        public List<int> rfidIds { get; set; }
        public string assignedUserId { get; set; }
    }

    public class AssignFxTaskViewModel
    {
        public List<int> fxRequestIds { get; set; }
        public string assignedUserId { get; set; }
    }

    public class FxTEDToFIViewModel
    {
        public int fxRequestId { get; set; }
        public string correctionMessage { get; set; }
    }

    public class MyFxTaskMoveViewModel
    {
        public int fxRequestId { get; set; }
        public string assignedUserId { get; set; }
        public string subject { get; set; }
        public string message { get; set; }
        //public string movementType { get; set; }
    }

    public class MyTaskMoveViewModel
    {
        public int rfidId { get; set; }
        public string assignedUserId { get; set; }
        public string subject { get; set; }
        public string message { get; set; }
        public string movementType { get; set; }
    }

    public class FxMyTaskCloseViewModel
    {
        public int fxRequestId { get; set; }
        public string status { get; set; }
        public string remarks { get; set; }
    }

    public class UpdateTRMSStatusViewModel
    {
        public int rfidId { get; set; }
    }

    public class MyTaskCloseViewModel
    {
        public int rfidId { get; set; }
        public string status { get; set; }
        public string remarks { get; set; }
        public string rejectionReasonCode { get; set; }
    }

    public class ReturnToExporterViewModel
    {
        public int rfidId { get; set; }
        public int shipmentId { get; set; }
        public string rejectionReasonCode { get; set; }
        public string noteToExporter { get; set; }
    }

    public class ACQViewModel
    {
        public int rfiId { get; set; }
        public List<ACQDetails> acqList { get; set; }
    }

    public class ACQDetails
    {
        public string name { get; set; }
        public decimal? quantity { get; set; }
    }

    public class MyTaskSaveCommentViewModel
    {
        public int? rfiDetailsId { get; set; }
        public int? shipmentId { get; set; }
        public decimal? fob { get; set; }
        public string htmlText { get; set; }
    }

    public class FxDashboardCardsViewModel
    {
        public int TotalNoOfApprovedFXRequests { get; set; }
        public int TotalNoOfPendingFXRequests { get; set; }
        public int TotalNoOfRejectedFXRequests { get; set; }
        public int TotalNoOfFXRequests { get; set; }
        public decimal TotalAmountOfApprovedFXRequests { get; set; }
        public decimal TotalAmountOfPendingFXRequests { get; set; }
        public decimal TotalAmountOfRejectedFXRequests { get; set; }
        public decimal TotalAmountOfFXRequests { get; set; }
        public string TotalApprovalBalance { get; set; }
    }

    public class DashboardCardsViewModel
    {
        public int TotalNoOfApprovedRFIs { get; set; }
        public int TotalNoOfPendingRFIs { get; set; }
        public int TotalNoOfRejectedRFIs { get; set; }
        public int TotalNoOfUnAssignedRFIs { get; set; }
        public int TotalNoOfRFIs { get; set; }
    }
}
