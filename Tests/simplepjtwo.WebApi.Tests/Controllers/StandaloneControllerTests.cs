using Microsoft.AspNetCore.Mvc;
using Moq;
using simplepjtwo.Application.Interfaces;
using simplepjtwo.WebApi.Controllers;
using System;
using System.Threading.Tasks;
using Xunit;

namespace simplepjtwo.WebApi.Tests.Controllers
{
    public class StandaloneControllerTests
    {
        private readonly Mock<IStandaloneService> _mockService;
        private readonly StandaloneController _controller;

        public StandaloneControllerTests()
        {
            _mockService = new Mock<IStandaloneService>();
            _controller = new StandaloneController(_mockService.Object);
        }

        [Fact]
        public async Task ChangeManagerAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int employeeId = 1;
            int managerId = 2;
            _mockService.Setup(s => s.ChangeManagerAsync(employeeId, managerId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.ChangeManagerAsync(employeeId, managerId);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.ChangeManagerAsync(employeeId, managerId), Times.Once);
        }

        [Fact]
        public async Task UpdateSalaryAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int employeeId = 1;
            decimal newSalary = 50000m;
            _mockService.Setup(s => s.UpdateSalaryAsync(employeeId, newSalary)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.UpdateSalaryAsync(employeeId, newSalary);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.UpdateSalaryAsync(employeeId, newSalary), Times.Once);
        }

        [Fact]
        public async Task UpdateSalary2Async_ValidInput_ReturnsOk()
        {
            // Arrange
            int employeeId = 1;
            decimal newSalary = 60000m;
            _mockService.Setup(s => s.UpdateSalary2Async(employeeId, newSalary)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.UpdateSalary2Async(employeeId, newSalary);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.UpdateSalary2Async(employeeId, newSalary), Times.Once);
        }

        [Fact]
        public async Task AddMarksAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int admissionNumber = 123;
            int marks = 85;
            _mockService.Setup(s => s.AddMarksAsync(admissionNumber, marks)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.AddMarksAsync(admissionNumber, marks);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.AddMarksAsync(admissionNumber, marks), Times.Once);
        }

        [Fact]
        public async Task ChangeDepartmentManagerAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int departmentId = 1;
            int managerId = 2;
            _mockService.Setup(s => s.ChangeDepartmentManagerAsync(departmentId, managerId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.ChangeDepartmentManagerAsync(departmentId, managerId);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.ChangeDepartmentManagerAsync(departmentId, managerId), Times.Once);
        }

        [Fact]
        public async Task ChangeSalaryAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int employeeId = 1;
            decimal newSalary = 70000m;
            _mockService.Setup(s => s.ChangeSalaryAsync(employeeId, newSalary)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.ChangeSalaryAsync(employeeId, newSalary);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.ChangeSalaryAsync(employeeId, newSalary), Times.Once);
        }

        [Fact]
        public async Task DeleteJobAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            string jobId = "DEV";
            _mockService.Setup(s => s.DeleteJobAsync(jobId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeleteJobAsync(jobId);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.DeleteJobAsync(jobId), Times.Once);
        }

        [Fact]
        public async Task DeleteRowsAsync_ValidInput_ReturnsOkWithDeletedRowsCount()
        {
            // Arrange
            string tableName = "employees";
            string condition = "salary > 50000";
            int expectedDeletedRows = 5;
            _mockService.Setup(s => s.DeleteRowsAsync(tableName, condition)).ReturnsAsync(expectedDeletedRows);

            // Act
            var result = await _controller.DeleteRowsAsync(tableName, condition);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedDeletedRows, okResult.Value);
            _mockService.Verify(s => s.DeleteRowsAsync(tableName, condition), Times.Once);
        }

        [Fact]
        public async Task GetHighestSalariedEmployeesAsync_ValidInput_ReturnsOkWithResult()
        {
            // Arrange
            int departmentId = 1;
            string expectedResult = "John, Jane";
            _mockService.Setup(s => s.GetHighestSalariedEmployeesAsync(departmentId)).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetHighestSalariedEmployeesAsync(departmentId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
            _mockService.Verify(s => s.GetHighestSalariedEmployeesAsync(departmentId), Times.Once);
        }

        [Fact]
        public async Task GetEmployeesByDeptAsync_ValidInput_ReturnsOkWithResult()
        {
            // Arrange
            int departmentId = 1;
            string expectedResult = "John, Jane";
            _mockService.Setup(s => s.GetEmployeesByDeptAsync(departmentId)).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetEmployeesByDeptAsync(departmentId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
            _mockService.Verify(s => s.GetEmployeesByDeptAsync(departmentId), Times.Once);
        }

        [Fact]
        public async Task GetEmployeesByJobAsync_ValidInput_ReturnsOkWithResult()
        {
            // Arrange
            string jobId = "DEV";
            string expectedResult = "John, Jane";
            _mockService.Setup(s => s.GetEmployeesByJobAsync(jobId)).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetEmployeesByJobAsync(jobId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
            _mockService.Verify(s => s.GetEmployeesByJobAsync(jobId), Times.Once);
        }

        [Fact]
        public async Task GetHighestPaidEmployeesAsync_ValidInput_ReturnsOkWithResult()
        {
            // Arrange
            int departmentId = 1;
            string expectedResult = "John, Jane";
            _mockService.Setup(s => s.GetHighestPaidEmployeesAsync(departmentId)).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetHighestPaidEmployeesAsync(departmentId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
            _mockService.Verify(s => s.GetHighestPaidEmployeesAsync(departmentId), Times.Once);
        }

        [Fact]
        public async Task GetJobHistoryAsync_ValidInput_ReturnsOkWithResult()
        {
            // Arrange
            int employeeId = 1;
            string expectedResult = "Developer, Manager";
            _mockService.Setup(s => s.GetJobHistoryAsync(employeeId)).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetJobHistoryAsync(employeeId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
            _mockService.Verify(s => s.GetJobHistoryAsync(employeeId), Times.Once);
        }

        [Fact]
        public async Task GetTopEmployeesAsync_ValidInput_ReturnsOkWithResult()
        {
            // Arrange
            string jobId = "DEV";
            string expectedResult = "John, Jane";
            _mockService.Setup(s => s.GetTopEmployeesAsync(jobId)).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetTopEmployeesAsync(jobId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
            _mockService.Verify(s => s.GetTopEmployeesAsync(jobId), Times.Once);
        }

        [Fact]
        public async Task ManagerJobHistoryAsync_ValidInput_ReturnsOkWithResult()
        {
            // Arrange
            int departmentId = 1;
            int? expectedResult = 3;
            _mockService.Setup(s => s.ManagerJobHistoryAsync(departmentId)).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.ManagerJobHistoryAsync(departmentId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
            _mockService.Verify(s => s.ManagerJobHistoryAsync(departmentId), Times.Once);
        }
    }
}
