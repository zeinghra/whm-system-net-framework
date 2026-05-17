using System;
using System.Collections.Generic;
using System.Linq;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository = new OrderRepository();
        private readonly OrderItemRepository _orderItemRepository = new OrderItemRepository();
        private readonly StockTransactionService _stockTransactionService = new StockTransactionService();
        private readonly InventoryService _inventoryService = new InventoryService();
        private readonly ActivityLogService _activityLogService = new ActivityLogService();

        public List<Order> GetAllOrders()
        {
            return _orderRepository.GetAllOrders();
        }

        public List<Order> GetAllOrdersByCustomer(int CustomerId)
        {
            return _orderRepository.GetAllOrdersByCustomerId(CustomerId);
        }

        private bool _DeleteAndCleanupOrder(int OrderId)
        {
            if (!_orderItemRepository.DeleteAllOrderItemsForOrder(OrderId))
                return false;
            return _orderRepository.DeleteOrder(OrderId);
        }
        private bool _AddOrderItemsForOrder(int orderId, List<CartItem> items)
        {
            bool isSuccesfull = true;
            foreach (CartItem item in items) // add all order items
            {
                OrderItem orderItem = new OrderItem()
                {
                    OrderId = orderId,
                    ItemId = item.ItemId,
                    SectionId = null,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                };
                if (!_orderItemRepository.AddOrderItem(orderItem))
                {
                    isSuccesfull = false;
                    break;
                }
            }
            return isSuccesfull;
        }
        private double _CalculateOrderTotal(List<CartItem> items)
        {
            double TotalValue = 0.00;
            foreach (CartItem item in items)
            {
                TotalValue += item.Quantity * item.UnitPrice;
            }
            return TotalValue;
        }
        private bool _GenerateOrderLog(int OrderId,DateTime PlacedDate)
        {
            ActivityLog activityLog = new ActivityLog()
            {
                UserId=UserSession.UserId,
                Action=ActivityLog.enActivityAction.Add,
                TableName="Orders",
                RecordId=OrderId,
                TimeStamp=PlacedDate 
            };
            return _activityLogService.AddNewLog(activityLog);
        }
        public bool PlaceOrder(OrderDTO orderDTO)
        {
            Order order = new Order()
            {
                CustomerId = orderDTO.CustomerId,
                UserId = orderDTO.UserId,
                PlacedDate = DateTime.Now,
                Status = Order.enOrderStatus.Pending,
                FullFillmentDate = null,
                TotalValue = null
            };

            if (!_orderRepository.PlaceOrder(order)) // if fail to place order return
                return false;

            if (!_AddOrderItemsForOrder(order.OrderId, orderDTO.CartItems)) // if one fail Delete everything
            {
                _DeleteAndCleanupOrder(order.OrderId);
                return false;
            }
            order.TotalValue = _CalculateOrderTotal(orderDTO.CartItems);

            if (!_orderRepository.UpdateOrder(order))
            {
                _DeleteAndCleanupOrder(order.OrderId);
                return false;
            }

            if(!_GenerateOrderLog(order.OrderId,order.PlacedDate))
            {
                return false;
            }

            return true;
        }

        private bool _CheckIfEnoughStorage(List<OrderItem> items)
        {
            if (items == null)
                return true;

            foreach (OrderItem item in items)
            {
                if (item.Quantity > _inventoryService.GetTotalQuantity(item.ItemId))
                    throw new InvalidOperationException($"Insufficient stock for item id {item.ItemId}. Requested {item.Quantity}, available {_inventoryService.GetTotalQuantity(item.ItemId)}.");
            }

            return true;
        }

        // Helper: get inventories for item sorted by Quantity desc
        private List<Inventory> _GetStockedItemsSorted(int itemId)
        {
            var stockedItems = _inventoryService.GetItemInAllSections(itemId) ?? new List<Inventory>();
            return stockedItems.OrderByDescending(i => i.Quantity).ToList();
        }

        // Helper: create StockTransaction for OUT and Order reference
        private StockTransaction _CreateOutTransaction(Order order, int itemId, int sectionId, int quantity)
        {
            return new StockTransaction()
            {
                ItemId = itemId,
                SectionId = sectionId,
                UserId = order.UserId, // TODO : CHANGE LATER TO REAL USER
                Type = StockTransaction.enTransactionType.OUT,
                Quantity = quantity,
                ReferenceType = StockTransaction.enReferenceType.Order,
                ReferenceId = order.OrderId,
                TransactionDate = DateTime.Now,
            };
        }
        // Helper: apply a transaction and update order item and inventory; returns false on any failure
        private bool _ApplyTransactionAndUpdateInventory(Order order, OrderItem orderItem, Inventory inventory, int quantity)
        {
            if (quantity <= 0)
                return true; // nothing to do

            StockTransaction transaction = _CreateOutTransaction(order, orderItem.ItemId, inventory.SectionId, quantity);

            if (!_stockTransactionService.AddNewTransaction(transaction))
                throw new InvalidOperationException($"Failed to add stock transaction for item id {orderItem.ItemId} in section {inventory.SectionId}.");

            orderItem.SectionId = inventory.SectionId;
            if (!_orderItemRepository.UpdateOrderItem(orderItem))
                throw new InvalidOperationException($"Failed to update order item (order id {order.OrderId}, item id {orderItem.ItemId}) with section id {inventory.SectionId}.");

            inventory.Quantity -= quantity;
            if (!_inventoryService.UpdateQuantity(inventory.ItemId, inventory.SectionId, inventory.Quantity))
                throw new InvalidOperationException($"Failed to update inventory for item id {inventory.ItemId} in section {inventory.SectionId}.");

            return true;
        }

        // Helper: fulfill a single order item by consuming from stocked inventories
        private bool _FulfillOrderItem(Order order, OrderItem orderItem)
        {
            var stockedItems = _GetStockedItemsSorted(orderItem.ItemId);
            if (stockedItems == null || stockedItems.Count == 0)
                throw new InvalidOperationException($"No inventory found for item id {orderItem.ItemId} to fulfill order id {order.OrderId}.");

            int remaining = orderItem.Quantity;

            // Quick path: first section can fulfill entire quantity
            if (stockedItems[0].Quantity >= remaining)
            {
                _ApplyTransactionAndUpdateInventory(order, orderItem, stockedItems[0], remaining);
                return true;
            }

            // Otherwise consume across sections
            for (int i = 0; i < stockedItems.Count && remaining > 0; i++)
            {
                var inv = stockedItems[i];
                if (inv.Quantity <= 0)
                    continue;

                int take = Math.Min(remaining, inv.Quantity);

                _ApplyTransactionAndUpdateInventory(order, orderItem, inv, take);

                remaining -= take;
            }

            if (remaining != 0)
                throw new InvalidOperationException($"Unable to fully fulfill order item. Item id {orderItem.ItemId}, order id {order.OrderId}, remaining quantity {remaining}.");

            return true;
        }

        public bool FullFillOrder(int OrderId)
        {
            // check if all quantites can be fullfilled if not throw
            List<OrderItem> items = _orderItemRepository.GetAllOrderItemsByOrderId(OrderId);
            Order order = _orderRepository.GetOrderById(OrderId);

            _CheckIfEnoughStorage(items);

            foreach (OrderItem orderItem in items)
            {
                _FulfillOrderItem(order, orderItem);
            }

            if (!_orderRepository.FullFillOrder(order))
                throw new InvalidOperationException($"Failed to mark order id {OrderId} as fulfilled.");

            return true;
        }

    }
}
