using InvestmentPlatform.Core.Services;
using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Tests.Unit.Services
{
    public class OrderExecutionLogicTests
    {
        [Theory]
        [InlineData(OrderSide.Buy, 100, 99, true)]     // цената падна под лимита
        [InlineData(OrderSide.Buy, 100, 100, true)]    // точно на лимита
        [InlineData(OrderSide.Buy, 100, 101, false)]   // още е над лимита
        [InlineData(OrderSide.Sell, 100, 101, true)]   // цената се качи над лимита
        [InlineData(OrderSide.Sell, 100, 100, true)]
        [InlineData(OrderSide.Sell, 100, 99, false)]
        [InlineData(OrderSide.Buy, 100, 0, false)]     // липсваща цена – не изпълняваме
        public void ShouldExecute_ReturnsExpectedResult(OrderSide side, double limitPrice, double currentPrice, bool expected)
        {
            var result = OrderService.ShouldExecute(side, (decimal)limitPrice, (decimal)currentPrice);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(AlertCondition.Above, 150, 151, true)]
        [InlineData(AlertCondition.Above, 150, 150, true)]
        [InlineData(AlertCondition.Above, 150, 149, false)]
        [InlineData(AlertCondition.Below, 150, 149, true)]
        [InlineData(AlertCondition.Below, 150, 151, false)]
        public void ShouldTrigger_ReturnsExpectedResult(AlertCondition condition, double targetPrice, double currentPrice, bool expected)
        {
            var result = PriceAlertService.ShouldTrigger(condition, (decimal)targetPrice, (decimal)currentPrice);

            Assert.Equal(expected, result);
        }
    }
}