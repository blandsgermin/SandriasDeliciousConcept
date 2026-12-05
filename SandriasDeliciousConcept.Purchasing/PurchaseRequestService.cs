using System;
using System.Data;
using SandriasDeliciousConcept.Data;

namespace SandriasDeliciousConcept.Purchasing
{
    public class PurchaseRequestService
    {
        private readonly PurchaseRequestRepository _repository;

        public PurchaseRequestService()
        {
            _repository = new PurchaseRequestRepository();
        }

        public int AddPurchaseRequest(
            string prNumber,
            string? requisitionReference,
            string requestedBy,
            DateTime requestDate,
            DateTime? requiredDate,
            string? purpose,
            decimal? estimatedBudget,
            int? rfId = null)
        {
            return _repository.Add(
                prNumber,
                requisitionReference,
                requestedBy,
                requestDate,
                requiredDate,
                purpose,
                estimatedBudget,
                rfId);
        }

        public DataTable GetAllPurchaseRequests()
        {
            return _repository.GetAll();
        }

        public DataSet GetPurchaseRequestById(int purchaseRequestID)
        {
            return _repository.GetById(purchaseRequestID);
        }

        public DataTable SearchPurchaseRequests(string searchText)
        {
            return _repository.Search(searchText);
        }

        public void UpdatePurchaseRequest(
            int purchaseRequestID,
            string? requisitionReference,
            string requestedBy,
            DateTime? requiredDate,
            string? purpose,
            decimal? estimatedBudget)
        {
            _repository.Update(
                purchaseRequestID,
                requisitionReference,
                requestedBy,
                requiredDate,
                purpose,
                estimatedBudget);
        }

        public void UpdatePurchaseRequestStatus(
            int purchaseRequestID,
            string requestStatus)
        {
            _repository.SetStatus(purchaseRequestID, requestStatus);
        }

        public void DeletePurchaseRequest(int purchaseRequestID)
        {
            _repository.Delete(purchaseRequestID);
        }

        public void AddPurchaseRequestItem(
            int purchaseRequestID,
            string? itemCode,
            string itemName,
            decimal quantity,
            string unit,
            decimal? estimatedUnitPrice,
            string? remarks,
            int? rfItemId = null)
        {
            _repository.AddItem(
                purchaseRequestID,
                itemCode,
                itemName,
                quantity,
                unit,
                estimatedUnitPrice,
                remarks,
                rfItemId);
        }

        public DataTable GetPurchaseRequestItems(int purchaseRequestID)
        {
            return _repository.GetItems(purchaseRequestID);
        }

        public void DeletePurchaseRequestItem(int requestItemID)
        {
            _repository.DeleteItem(requestItemID);
        }

        public DataTable GetApprovedRequisitions()
        {
            return _repository.GetApprovedRequisitions();
        }

        public DataTable GetRequisitionItems(int rfId)
        {
            return _repository.GetRequisitionItems(rfId);
        }
    }
}