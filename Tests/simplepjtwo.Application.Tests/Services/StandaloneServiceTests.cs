using System;
using System.Threading.Tasks;
using Moq;
using simplepjtwo.Application.DTOs;
using simplepjtwo.Application.Interfaces;
using simplepjtwo.Application.Services;
using simplepjtwo.Domain.Repositories;
using Xunit;

namespace simplepjtwo.Application.Tests.Services
{
    public class StandaloneServiceTests
    {
        private readonly Mock<ISalary_historyRepository> _mockSalaryHistoryRepository;
        private readonly StandaloneService _standaloneService;

        public StandaloneServiceTests()
        {
            _mockSalaryHistoryRepository = new Mock<ISalary_historyRepository>();
            _standaloneService = new StandaloneService(_mockSalaryHistoryRepository.Object);
        }

        [Fact]
        public async Task UpdateSalaryAsync_ShouldThrowException_WhenSalaryDecreased()
        {
            // Arrange
            var salaryHistoryDto = new SalaryHistoryDto { EmployeeId = 1, NewSalary = 5000 };
            var currentSalaryHistory = new SalaryHistoryDto { EmployeeId = 1, NewSalary = 6000, Changed = DateTime.Now.AddMonths(-4) };

            _mockSalaryHistoryRepository.Setup(repo => repo.GetByIdAsync(salaryHistoryDto.EmployeeId))
                .ReturnsAsync(currentSalaryHistory);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.UpdateSalaryAsync(salaryHistoryDto));
            Assert.Equal("Salary cannot be decreased", exception.Message);
        }

        [Fact]
        public async Task UpdateSalaryAsync_ShouldThrowException_WhenSalaryChangedWithin3Months()
        {
            // Arrange
            var salaryHistoryDto = new SalaryHistoryDto { EmployeeId = 1, NewSalary = 7000 };
            var currentSalaryHistory = new SalaryHistoryDto { EmployeeId = 1, NewSalary = 6000, Changed = DateTime.Now.AddDays(-60) };

            _mockSalaryHistoryRepository.Setup(repo => repo.GetByIdAsync(salaryHistoryDto.EmployeeId))
                .ReturnsAsync(currentSalaryHistory);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.UpdateSalaryAsync(salaryHistoryDto));
            Assert.Equal("Salary cannot be changed within 3 months of previous change", exception.Message);
        }

        [Fact]
        public async Task UpdateSalaryAsync_ShouldUpdateSalary_WhenValidConditions()
        {
            // Arrange
            var salaryHistoryDto = new SalaryHistoryDto { EmployeeId = 1, NewSalary = 7000 };
            var currentSalaryHistory = new SalaryHistoryDto { EmployeeId = 1, NewSalary = 6000, Changed = DateTime.Now.AddMonths(-4) };

            _mockSalaryHistoryRepository.Setup(repo => repo.GetByIdAsync(salaryHistoryDto.EmployeeId))
                .ReturnsAsync(currentSalaryHistory);

            // Act
            await _standaloneService.UpdateSalaryAsync(salaryHistoryDto);

            // Assert
            _mockSalaryHistoryRepository.Verify(repo => repo.UpdateAsync(It.Is<SalaryHistoryDto>(sh => sh.NewSalary == 7000)), Times.Once);
        }
    }
}
