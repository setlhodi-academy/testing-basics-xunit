using System;
using System.Collections.Generic;
using System.Text;
using Testing.Basics.Bank;
using Testing.Basics.Exceptions;
using Testing.Basics.Services;
using Xunit;

namespace Testing.Basics.Tests.Bank
{
    public class FakeNotificationService : INotificationService
    {
        public void NotifyAllChannels(string message)
        {
            Console.WriteLine($"Fake notification sent: {message}");
        }

        public void SendEmail(string message)
        {
            Console.WriteLine($"Fake email sent: {message}");
        }

        public void SendSms(string message)
        {
            Console.WriteLine($"Fake SMS sent: {message}");
        }
    }
    public class BankAccountTests
    {
        // [Fact(Skip = "Test fails due to being tightly coupled to Notification Service")]
        [Fact]
        public void Deposit_WhenDepositingAmountGreaterThanZero_ReturnBalance()
        {
            //ARRANGE
            var notificationService = new FakeNotificationService();
            var sut = new BankAccount(200, notificationService);
            //ACT
            sut.Deposit(100);

            //ASSERT
            Assert.Equal(300, sut.Balance);

        }

        [Fact]
        public void Deposit_WhenAttemptingToDepositZeroAmount_ReturnZeroBalanceException()
        {
            // var sut = new BankAccount(200);

            // Assert.Throws<ZeroDepositException>(() => sut.Deposit(0));
        }
    }
}
