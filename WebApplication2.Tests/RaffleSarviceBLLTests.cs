using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using WebApplication2.BLL;
using WebApplication2.DAL;
using WebApplication2.Models;
using Xunit;

namespace WebApplication2.Tests
{
    public class RaffleSarviceBLLTests
    {
        private StoreContext CreateContext(string databaseName)
        {
            var options = new DbContextOptionsBuilder<StoreContext>()
                .UseInMemoryDatabase(databaseName)
                .Options;

            return new StoreContext(options);
        }

        private async Task SeedGiftAsync(StoreContext context, int giftId)
        {
            var category = new CategoryModel
            {
                Id = 1,
                Name = "Category"
            };

            var donor = new DonorModel
            {
                Id = 1,
                Name = "Donor",
                Email = "donor@example.com"
            };

            var gift = new GiftModel
            {
                Id = giftId,
                Name = "Test Gift",
                TicketPrice = 10m,
                CategoryId = category.Id,
                Category = category,
                DonorId = donor.Id,
                Donor = donor
            };

            context.Categories.Add(category);
            context.Donors.Add(donor);
            context.Gifts.Add(gift);

            await context.SaveChangesAsync();
        }

        private async Task SeedUsersAsync(StoreContext context, params int[] userIds)
        {
            foreach (var id in userIds)
            {
                context.Users.Add(new UserModel
                {
                    Id = id,
                    Name = $"User{id}",
                    Email = $"user{id}@example.com",
                    Password = "Password123!",
                    Role = UserRole.Customer
                });
            }

            await context.SaveChangesAsync();
        }

        private async Task SeedOrdersAndTicketsAsync(StoreContext context, int giftId, IReadOnlyCollection<(int UserId, int Quantity)> purchases)
        {
            var orders = new List<OrderModel>();
            var tickets = new List<OrderTicketModel>();

            var orderId = 1;

            foreach (var purchase in purchases)
            {
                var user = await context.Users.FindAsync(purchase.UserId);
                if (user == null)
                {
                    throw new InvalidOperationException($"User {purchase.UserId} must exist before seeding tickets.");
                }

                var order = new OrderModel
                {
                    Id = orderId++,
                    UserId = purchase.UserId,
                    User = user,
                    IsDraft = false,
                    OrderDate = DateTime.UtcNow,
                    TotalAmount = purchase.Quantity * 10,
                    OrderItems = new List<OrderTicketModel>()
                };

                var ticket = new OrderTicketModel
                {
                    Id = order.Id,
                    Order = order,
                    OrderId = order.Id,
                    GiftId = giftId,
                    Quantity = purchase.Quantity
                };

                order.OrderItems.Add(ticket);
                orders.Add(order);
                tickets.Add(ticket);
            }

            context.Orders.AddRange(orders);
            context.OrderTicket.AddRange(tickets);
            await context.SaveChangesAsync();
        }

        private RaffleSarviceBLL CreateService(StoreContext context, Mock<IWinnerDAL> winnerDalMock, Mock<IEmailService> emailServiceMock)
        {
            return new RaffleSarviceBLL(
                context,
                winnerDalMock.Object,
                emailServiceMock.Object,
                new Mock<ILogger<RaffleSarviceBLL>>().Object);
        }

        [Fact]
        public async Task RunRaffle_WithMultipleTicketPurchasers_ReturnsOneOfThePurchasersAsWinner()
        {
            const int giftId = 100;
            const int user1 = 1;
            const int user2 = 2;

            using var context = CreateContext(nameof(RunRaffle_WithMultipleTicketPurchasers_ReturnsOneOfThePurchasersAsWinner));
            await SeedGiftAsync(context, giftId);
            await SeedUsersAsync(context, user1, user2);
            await SeedOrdersAndTicketsAsync(context, giftId, new[] { (user1, 1), (user2, 2) });

            var winnerDalMock = new Mock<IWinnerDAL>();
            winnerDalMock.Setup(x => x.IsGiftAlreadyWonAsync(giftId)).ReturnsAsync(false);
            winnerDalMock.Setup(x => x.AddWinner(It.IsAny<WinnerModel>()))
                .Returns<WinnerModel>(async winner =>
                {
                    context.Winners.Add(winner);
                    await context.SaveChangesAsync();
                });

            var emailServiceMock = new Mock<IEmailService>();
            emailServiceMock.Setup(x => x.SendWinnerNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var service = CreateService(context, winnerDalMock, emailServiceMock);

            var winner = await service.RunRaffle(giftId);

            Assert.NotNull(winner);
            Assert.Equal(giftId, winner.GiftId);
            Assert.Contains(winner.UserId, new[] { user1, user2 });

            winnerDalMock.Verify(x => x.AddWinner(It.Is<WinnerModel>(w => w.GiftId == giftId && (w.UserId == user1 || w.UserId == user2))), Times.Once);
            emailServiceMock.Verify(x => x.SendWinnerNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task RunRaffle_WithNoPurchasers_ReturnsNullAndDoesNotRecordWinner()
        {
            const int giftId = 200;

            using var context = CreateContext(nameof(RunRaffle_WithNoPurchasers_ReturnsNullAndDoesNotRecordWinner));
            await SeedGiftAsync(context, giftId);

            var winnerDalMock = new Mock<IWinnerDAL>();
            winnerDalMock.Setup(x => x.IsGiftAlreadyWonAsync(giftId)).ReturnsAsync(false);

            var emailServiceMock = new Mock<IEmailService>();

            var service = CreateService(context, winnerDalMock, emailServiceMock);

            var winner = await service.RunRaffle(giftId);

            Assert.Null(winner);
            winnerDalMock.Verify(x => x.AddWinner(It.IsAny<WinnerModel>()), Times.Never);
            emailServiceMock.Verify(x => x.SendWinnerNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task RunRaffle_WithSinglePurchaserAllTickets_ReturnsThatSinglePurchaserAsWinner()
        {
            const int giftId = 300;
            const int userId = 5;

            using var context = CreateContext(nameof(RunRaffle_WithSinglePurchaserAllTickets_ReturnsThatSinglePurchaserAsWinner));
            await SeedGiftAsync(context, giftId);
            await SeedUsersAsync(context, userId);
            await SeedOrdersAndTicketsAsync(context, giftId, new[] { (userId, 10) });

            var winnerDalMock = new Mock<IWinnerDAL>();
            winnerDalMock.Setup(x => x.IsGiftAlreadyWonAsync(giftId)).ReturnsAsync(false);
            winnerDalMock.Setup(x => x.AddWinner(It.IsAny<WinnerModel>()))
                .Returns<WinnerModel>(async winner =>
                {
                    context.Winners.Add(winner);
                    await context.SaveChangesAsync();
                });

            var emailServiceMock = new Mock<IEmailService>();
            emailServiceMock.Setup(x => x.SendWinnerNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var service = CreateService(context, winnerDalMock, emailServiceMock);

            var winner = await service.RunRaffle(giftId);

            Assert.NotNull(winner);
            Assert.Equal(giftId, winner.GiftId);
            Assert.Equal(userId, winner.UserId);
            winnerDalMock.Verify(x => x.AddWinner(It.Is<WinnerModel>(w => w.GiftId == giftId && w.UserId == userId)), Times.Once);
            emailServiceMock.Verify(x => x.SendWinnerNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }
    }
}
