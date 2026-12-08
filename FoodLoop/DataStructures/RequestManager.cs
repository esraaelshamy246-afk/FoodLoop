using System.Collections.Generic;
using FoodLoop.Models;

namespace FoodLoop
{
    public class RequestManager
    {
        private Queue<DonationRequest> pendingRequests =
            new Queue<DonationRequest>();

        private List<DonationRequest> allRequests =
            new List<DonationRequest>();

        public void SubmitRequest(DonationRequest request)
        {
            if (request == null)
                return;

            request.Status = RequestStatus.Pending.ToString();

            pendingRequests.Enqueue(request);
            allRequests.Add(request);
        }

        public List<DonationRequest> GetAllRequests()
        {
            return allRequests;
        }

        public List<DonationRequest> GetPendingRequests()
        {
            return new List<DonationRequest>(pendingRequests);
        }

        public int GetTotalRequests()
        {
            return allRequests.Count;
        }

        public int GetPendingCount()
        {
            return pendingRequests.Count;
        }

        public int GetApprovedCount()
        {
            int count = 0;

            foreach (DonationRequest request in allRequests)
            {
                if (request.Status == RequestStatus.Approved.ToString())
                {
                    count++;
                }
            }

            return count;
        }

        public bool ApproveRequest(int requestId)
        {
            return ChangeStatus(
                requestId,
                RequestStatus.Approved.ToString()
            );
        }

        public bool RejectRequest(int requestId)
        {
            return ChangeStatus(
                requestId,
                RequestStatus.Rejected.ToString()
            );
        }

        private bool ChangeStatus(int requestId, string status)
        {
            Queue<DonationRequest> tempQueue =
                new Queue<DonationRequest>();

            bool found = false;

            while (pendingRequests.Count > 0)
            {
                DonationRequest request = pendingRequests.Dequeue();

                if (request.RequestId == requestId && !found)
                {
                    request.Status = status;
                    found = true;
                }
                else
                {
                    tempQueue.Enqueue(request);
                }
            }

            pendingRequests = tempQueue;

            return found;
        }
    }
}