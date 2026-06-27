using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;
        private readonly OrderItemRepository _orderItemRepository;
        private readonly StockTransactionService _stockTransactionService;
        private readonly InventoryService _inventoryService;
        private readonly ActivityLogService _activityLogService;
        private readonly WorkerService _workerService;
        private readonly TaskService _taskService;

        public OrderService(StockTransactionService stockTransactionService, InventoryService inventoryService, ActivityLogService activityLogService, WorkerService workerService, TaskService taskService)
        {
            _orderRepository = new OrderRepository();
            _orderItemRepository = new OrderItemRepository();
            _stockTransactionService = stockTransactionService;
            _inventoryService = inventoryService;
            _activityLogService = activityLogService;
            _workerService = workerService;
            _taskService = taskService;
        }

        public List<Order> GetAllOrders()
        {
            return _orderRepository.GetAllOrders();
        }

        public List<Order> GetAllOrdersByCustomer(int CustomerId)
        {
            return _orderRepository.GetAllOrdersByCustomerId(CustomerId);
        }

        public List<OrderItemViewModel> GetAllOrderItemWithItemAndSectionName(int orderId)
        {
            return _orderRepository.GetAllOrderItemWithItemAndSectionNames(orderId);
        }

        public List<OrderItem> GetOrderItemsByOrderId(int orderId)
        {
            return _orderItemRepository.GetAllOrderItemsByOrderId(orderId);
        }
        public OrderDetailsViewModel GetOrderDetailsById(int orderId)
        {
            return _orderRepository.GetOrderDetailsById(orderId);
        }
        public Order GetOrderById(int orderID)
        {
            return _orderRepository.GetOrderById(orderID);
        }

        private bool _AddOrderItemsForOrder(int orderId, List<CartItem> items)
        {
            bool isSuccessfull = true;
            foreach (CartItem item in items)
            {
                OrderItem orderItem = new OrderItem()
                {
                    OrderId = orderId,
                    ItemId = item.ItemId,
                    SectionId = null, // Remains null until PrepareOrder allocates it
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                };
                if (!_orderItemRepository.AddOrderItem(orderItem))
                {
                    isSuccessfull = false;
                    break;
                }
            }
            return isSuccessfull;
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

        private bool _GenerateOrderDoneLog(int OrderId,DateTime OrderDoneDate)
        {
            ActivityLog activityLog = new ActivityLog()
            {
                UserId = UserSession.UserId,
                Action = ActivityLog.enActivityAction.Add,
                TableName = "Orders",
                RecordId = OrderId,
                TimeStamp = OrderDoneDate,
                Details = $"Order with id {OrderId} is Done at {OrderDoneDate}"
            };
            return _activityLogService.AddNewLog(activityLog);
        }
        private bool _GenerateOrderPendingLog(int OrderId,DateTime StartPreparing)
        {
            ActivityLog activityLog = new ActivityLog()
            {
                UserId = UserSession.UserId,
                Action = ActivityLog.enActivityAction.Add,
                TableName = "Orders",
                RecordId = OrderId,
                TimeStamp = StartPreparing,
                Details = $"Pending Order with id {OrderId} at {StartPreparing}"
            };
            return _activityLogService.AddNewLog(activityLog);
        }
        private bool _GenerateOrderPlacedLog(int OrderId, DateTime PlacedDate)
        {
            ActivityLog activityLog = new ActivityLog()
            {
                UserId = UserSession.UserId,
                Action = ActivityLog.enActivityAction.Add,
                TableName = "Orders",
                RecordId = OrderId,
                TimeStamp = PlacedDate,
                Details = $"Placed Order with id {OrderId} at {PlacedDate}"
            };
            return _activityLogService.AddNewLog(activityLog);
        }
        private bool _GenerateOrderLog(int OrderId, DateTime PlacedDate, Order.enOrderStatus OrderStatus)
        {
            switch (OrderStatus)
            {
                case Order.enOrderStatus.Pending:
                    return _GenerateOrderPlacedLog(OrderId, PlacedDate);
                case Order.enOrderStatus.Preparing:
                    return _GenerateOrderPendingLog(OrderId, PlacedDate);
                case Order.enOrderStatus.Done:
                    return _GenerateOrderDoneLog(OrderId, PlacedDate);
                default:
                    ActivityLog activityLog = new ActivityLog()
                    {
                        UserId = UserSession.UserId,
                        Action = ActivityLog.enActivityAction.Add,
                        TableName = "Orders",
                        RecordId = OrderId,
                        TimeStamp = PlacedDate,
                        Details = $" Order with id {OrderId} Faild"
                    };

                    return _activityLogService.AddNewLog(activityLog);
            }
        }

        public bool PlaceOrder(OrderDTO orderDTO)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                Order order = new Order()
                {
                    CustomerId = orderDTO.CustomerId,
                    UserId = UserSession.UserId,
                    PlacedDate = DateTime.Now,
                    Status = Order.enOrderStatus.Pending,
                    FullFillmentDate = null,
                    TotalValue = _CalculateOrderTotal(orderDTO.CartItems)
                };

                if (!_orderRepository.PlaceOrder(order))
                    return false;

                if (!_AddOrderItemsForOrder(order.OrderId, orderDTO.CartItems))
                    return false;

                if (!_orderRepository.UpdateOrder(order))
                    return false;

                if (!_GenerateOrderLog(order.OrderId, order.PlacedDate,order.Status))
                    return false;

                scope.Complete();
                return true;
            }
        }

        private bool _CheckIfEnoughStorage(List<OrderItem> items)
        {
            if (items == null) return true;

            foreach (OrderItem item in items)
            {
                if (item.Quantity > _inventoryService.GetTotalQuantity(item.ItemId))
                    throw new InvalidOperationException($"Insufficient stock for item id {item.ItemId}. Requested {item.Quantity}, available {_inventoryService.GetTotalQuantity(item.ItemId)}.");
            }
            return true;
        }

        private List<Inventory> _GetStockedItemsSorted(int itemId)
        {
            var stockedItems = _inventoryService.GetItemInAllSections(itemId) ?? new List<Inventory>();
            return stockedItems.OrderByDescending(i => i.Quantity).ToList();
        }

        private StockTransaction _CreateOutTransaction(Order order, int itemId, int sectionId, int quantity)
        {
            return new StockTransaction()
            {
                ItemId = itemId,
                SectionId = sectionId,
                UserId = UserSession.UserId,
                Type = StockTransaction.enTransactionType.OUT,
                Quantity = quantity,
                ReferenceType = StockTransaction.enReferenceType.Order,
                ReferenceId = order.OrderId,
                TransactionDate = DateTime.Now,
            };
        }

        // STAGE 2: PREPARE ORDER (Task Assignment & Splitting)

        public bool PrepareOrder(int orderId)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                Order order = _orderRepository.GetOrderById(orderId);
                if (order == null || order.Status != Order.enOrderStatus.Pending) return false;

                List<Worker> availableWorkers = _workerService.GetAvailableWorkersSortedByLeastRecent();
                if (availableWorkers.Count == 0)
                    throw new InvalidOperationException("Cannot prepare order: No active staff available.");

                List<OrderItem> items = _orderItemRepository.GetAllOrderItemsByOrderId(orderId);
                _CheckIfEnoughStorage(items); // Fast fail if short on total stock

                foreach (OrderItem originalItem in items)
                {
                    int remainingToAssign = originalItem.Quantity;
                    var stockedItems = _GetStockedItemsSorted(originalItem.ItemId);

                    bool isFirstAssignment = true;

                    foreach (var inventory in stockedItems)
                    {
                        if (remainingToAssign <= 0) break;
                        if (inventory.Quantity <= 0) continue;

                        int take = Math.Min(remainingToAssign, inventory.Quantity);

                        // HANDLE ORDER ITEM SPLITTING
                        if (isFirstAssignment)
                        {
                            // Modify the existing null-section OrderItem
                            originalItem.SectionId = inventory.SectionId;
                            originalItem.Quantity = take;
                            if (!_orderItemRepository.UpdateOrderItem(originalItem))
                                throw new Exception("Failed to update base order item section.");
                            isFirstAssignment = false;
                        }
                        else
                        {
                            // Create new OrderItem for the split section
                            OrderItem splitItem = new OrderItem()
                            {
                                OrderId = orderId,
                                ItemId = originalItem.ItemId,
                                SectionId = inventory.SectionId,
                                Quantity = take,
                                UnitPrice = originalItem.UnitPrice
                            };
                            if (!_orderItemRepository.AddOrderItem(splitItem))
                                throw new Exception("Failed to insert split order item.");
                        }

                        // --- 2. ASSIGN WORKER TASK ---
                        Worker assignedWorker = availableWorkers[0];
                        Task pickingTask = new Task()
                        {
                            OrderId = orderId,
                            ItemId = originalItem.ItemId,
                            SectionId = inventory.SectionId,
                            WorkerId = assignedWorker.WorkerId,
                            QuantityToPick = take,
                            Status = Task.enTaskStatus.Pending,
                        };

                        if (!_taskService.AddNewTask(pickingTask))
                            throw new Exception("Failed to create picking task.");

                        if (!_workerService.UpdateLastAssignedDate(assignedWorker.WorkerId, DateTime.Now))
                            throw new Exception("Failed to update worker assignment date.");

                        // Rotate worker locally for fair distribution
                        availableWorkers.RemoveAt(0);
                        availableWorkers.Add(assignedWorker);

                        remainingToAssign -= take;
                    }

                    if (remainingToAssign > 0)
                        throw new InvalidOperationException($"Critical failure: Not enough physical stock mapped for Item ID: {originalItem.ItemId}");
                }

                order.Status = Order.enOrderStatus.Preparing;
                if (!_orderRepository.UpdateOrder(order)) return false;

                if(!_GenerateOrderLog(order.OrderId, DateTime.Now, order.Status))
                    throw new Exception("Failed to generate order status log.");

                scope.Complete();
                return true;
            }
        }

        // STAGE 3: FULFILL ORDER (Final Stock Pull)

        public bool FullFillOrder(int OrderId)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                Order order = _orderRepository.GetOrderById(OrderId);
                if (order.Status != Order.enOrderStatus.Preparing)
                    throw new InvalidOperationException("Order must be 'Preparing' to be fulfilled.");

                // Guard: Are tasks done? (Requires GetTasksByOrderId in your TaskService)
                List<Task> tasks = _taskService.GetTasksByOrderId(OrderId);
                if (tasks.Any(t => t.Status != Task.enTaskStatus.Done))
                    throw new InvalidOperationException("Cannot fulfill order: Floor workers have not completed their picking tasks.");

                // Fetch items
                List<OrderItem> preparedItems = _orderItemRepository.GetAllOrderItemsByOrderId(OrderId);

                // Process physical stock deductions
                foreach (OrderItem preparedItem in preparedItems)
                {
                    if (preparedItem.SectionId == null)
                        throw new InvalidOperationException($"Data Corruption: OrderItem {preparedItem.ItemId} has no assigned section.");

                    StockTransaction transaction = _CreateOutTransaction(order, preparedItem.ItemId, preparedItem.SectionId.Value, preparedItem.Quantity);

                    if (!_stockTransactionService.AddNewTransaction(transaction))
                        throw new InvalidOperationException($"Failed to generate stock transaction for item id {preparedItem.ItemId}.");
                }

                order.Status = Order.enOrderStatus.Done;
                order.FullFillmentDate = DateTime.Now;
                if (!_orderRepository.UpdateOrder(order))
                    throw new InvalidOperationException($"Failed to mark order id {OrderId} as fulfilled.");
                if(!_GenerateOrderLog(order.OrderId, order.FullFillmentDate.Value, order.Status))
                    throw new Exception("Failed to generate order status log.");

                scope.Complete(); // commit changes
                return true;
            }
           
        }
    }
}