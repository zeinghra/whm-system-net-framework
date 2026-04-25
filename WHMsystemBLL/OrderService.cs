using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository = new OrderRepository();
        private readonly OrderItemRepository _orderItemRepository = new OrderItemRepository();
        private readonly StockTransactionService _stockTransactionService = new StockTransactionService();

        // placing order

        // set customer id user id and placed date and order status to pending and total value to 0
        // insert order items in the order items


    }
}
