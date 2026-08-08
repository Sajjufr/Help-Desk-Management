using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using HelpDesk.Api.Controllers;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;

namespace HelpDesk.Tests
{
    public class TicketControllerTests
    {
        private readonly Mock<ITicketRepository> _mockRepo;
        private readonly TicketController _controller;

        public TicketControllerTests()
        {
            _mockRepo = new Mock<ITicketRepository>();
            _controller = new TicketController(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAllTickets_ReturnsOkResult_WhenTicketsExist()
        {
            // Arrange
            var tickets = new List<Ticket>
            {
                new Ticket { Id = 1, Title = "Printer Bug", Description = "Not printing", Priority = "High", Status = "Open", RaisedBy = "Alice", CreatedDate = DateTime.Now },
                new Ticket { Id = 2, Title = "Network Issue", Description = "Wifi down", Priority = "Medium", Status = "In Progress", RaisedBy = "Bob", CreatedDate = DateTime.Now }
            };
            _mockRepo.Setup(repo => repo.GetAllTicketsAsync()).ReturnsAsync(tickets);

            // Act
            var result = await _controller.GetAllTickets();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
            Assert.Equal(2, returnTickets.Count);
        }

        [Fact]
        public async Task GetTicketById_ReturnsOkResult_WhenTicketExists()
        {
            // Arrange
            var ticket = new Ticket { Id = 1, Title = "Software Crash", Description = "App crashes on launch", Priority = "High", Status = "Open", RaisedBy = "Charlie", CreatedDate = DateTime.Now };
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(1)).ReturnsAsync(ticket);

            // Act
            var result = await _controller.GetTicketById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTicket = Assert.IsType<Ticket>(okResult.Value);
            Assert.Equal(1, returnTicket.Id);
        }

        [Fact]
        public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(999)).ReturnsAsync((Ticket)null!);

            // Act
            var result = await _controller.GetTicketById(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully()
        {
            // Arrange
            var ticketToCreate = new Ticket { Title = "Monitor Flicker", Description = "Flickering screen", Priority = "Low", Status = "Open", RaisedBy = "Dave", CreatedDate = DateTime.Now };
            _mockRepo.Setup(repo => repo.CreateTicketAsync(ticketToCreate)).ReturnsAsync(1);

            // Act
            var result = await _controller.CreateTicket(ticketToCreate);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var createdTicket = Assert.IsType<Ticket>(okResult.Value);
            Assert.Equal("Monitor Flicker", createdTicket.Title);
        }

        [Fact]
        public async Task CreateTicket_ReturnsBadRequest_WhenTicketIsNull()
        {
            // Act
            var result = await _controller.CreateTicket(null!);

            // Assert
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist()
        {
            // Arrange
            var status = "Open";
            var tickets = new List<Ticket>
            {
                new Ticket { Id = 1, Title = "Ticket 1", Description = "Desc 1", Priority = "Low", Status = "Open", RaisedBy = "Eve", CreatedDate = DateTime.Now }
            };
            _mockRepo.Setup(repo => repo.GetTicketsByStatusAsync(status)).ReturnsAsync(tickets);

            // Act
            var result = await _controller.GetTicketsByStatus(status);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
            Assert.Single(returnTickets);
            Assert.Equal("Open", returnTickets[0].Status);
        }
    }
}
