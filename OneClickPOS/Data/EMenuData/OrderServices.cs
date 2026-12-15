using Newtonsoft.Json;
using OneClickPOS.Data.EMenuData.Business;
using OneClickPOS.Data.EMenuData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OneClickPOS.Data.EMenuData
{
    public class OrderServices
    {
        ApiService service = new ApiService();
        public async Task<List<Order>> GetMyOrders(string serial)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenusOrders/GetOrders{serial}";
                var responseString = await service.GetDataAsync(url); 
                MyOrdersRoot result = JsonConvert.DeserializeObject<MyOrdersRoot>(responseString);
                return result.items;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<List<OrderItem>> GetOrderItems(int orderId)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenusOrders/GetOrderDetails/{orderId}";
                var responseString = await service.GetDataAsync(url);
                OrderItemsRoot result = JsonConvert.DeserializeObject<OrderItemsRoot>(responseString);
                return result.result;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }
        
        public async Task<bool?> ReceiveOrder(int orderId, decimal? cost)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenusOrders/Receive/{orderId}";
                if (cost != null)
                    url = $"{url}?DeliveryService={cost}";
                var responseString = await service.PostDataAsync(url, string.Empty);
                return true;
                //return response.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<bool?> CancelOrder(int orderId, string reason)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenusOrders/Cancel/{orderId}";
                var json = JsonConvert.SerializeObject(new
                {
                    refuseReason = reason
                });
                var responseString = await service.PostDataAsync(url, json);
                return true;
                //return response.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<bool?> CompleteOrder(int orderId)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenusOrders/Complete/{orderId}";
                var responseString = await service.PostDataAsync(url, string.Empty);
                return true;
                //return response.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<bool?> DeliverOrder(int orderId)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenusOrders/Deliver/{orderId}";
                var responseString = await service.PostDataAsync(url, string.Empty);
                return true;
                //return response.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }
    }
}
