
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Interfaces;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repositories.Interfaces;
using HospitalManagement.API.Services;
using Moq;
using Xunit;

namespace HospitalManagement.Tests
{
    public class PatientServiceTests
    {
        [Fact]
        public async Task GetAllPatientsAsync_ReturnsPatientList()
        {
            // Arrange
            var patients = new List<Patient>
            {
                new Patient
                {
                    PatientId = 1,
                    Name = "John",
                    Age = 30,
                    Gender = "Male",
                    PhoneNumber = "9876543210"
                }
            };

            var mockRepository = new Mock<IPatientRepository>();

            mockRepository
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(patients);

            var patientService =
                new PatientService(mockRepository.Object);

            // Act
            var result = await patientService.GetAllPatientsAsync();

            // Assert
            Assert.Single(result);
            Assert.Equal("John", result[0].Name);
            Assert.Equal(30, result[0].Age);
        }


        [Fact]
        public async Task GetPatientByIdAsync_WhenPatientExists_ReturnsPatient()
        {
            // Arrange
            var patient = new Patient
            {
                PatientId = 1,
                Name = "John",
                Age = 30,
                Gender = "Male",
                PhoneNumber = "9876543210"
            };

            var mockRepository = new Mock<IPatientRepository>();

            mockRepository
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync(patient);

            var patientService =
                new PatientService(mockRepository.Object);

            // Act
            var result = await patientService.GetPatientByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.PatientId);
            Assert.Equal("John", result.Name);
        }


        [Fact]
        public async Task GetPatientByIdAsync_WhenPatientDoesNotExist_ReturnsNull()
        {
            // Arrange
            var mockRepository = new Mock<IPatientRepository>();

            mockRepository
                .Setup(repo => repo.GetByIdAsync(100))
                .ReturnsAsync((Patient?)null);

            var patientService =
                new PatientService(mockRepository.Object);

            // Act
            var result = await patientService.GetPatientByIdAsync(100);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreatePatientAsync_ReturnsCreatedPatient()
        {
            // Arrange
            var dto = new CreatePatientDto
            {
                Name = "David",
                Age = 25,
                Gender = "Male",
                PhoneNumber = "9876543210"
            };

            var mockRepository = new Mock<IPatientRepository>();

            mockRepository
                .Setup(repo => repo.AddAsync(It.IsAny<Patient>()))
                .ReturnsAsync((Patient p) =>
                {
                    p.PatientId = 2;
                    return p;
                });

            var service = new PatientService(mockRepository.Object);

            // Act
            var result = await service.CreatePatientAsync(dto);

            // Assert
            Assert.Equal(2, result.PatientId);
            Assert.Equal("David", result.Name);
        }

        [Fact]
        public async Task UpdatePatientAsync_WhenPatientExists_ReturnsUpdatedPatient()
        {
            // Arrange
            var dto = new UpdatePatientDto
            {
                Name = "David Updated",
                Age = 26,
                Gender = "Male",
                PhoneNumber = "9876543210"
            };

            var mockRepository = new Mock<IPatientRepository>();

            mockRepository
                .Setup(repo => repo.UpdateAsync(1, It.IsAny<Patient>()))
                .ReturnsAsync((int id, Patient p) =>
                {
                    p.PatientId = id;
                    return p;
                });

            var service = new PatientService(mockRepository.Object);

            // Act
            var result = await service.UpdatePatientAsync(1, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("David Updated", result.Name);
            Assert.Equal(26, result.Age);
        }

        [Fact]
        public async Task DeletePatientAsync_WhenPatientExists_ReturnsTrue()
        {
            // Arrange
            var mockRepository = new Mock<IPatientRepository>();

            mockRepository
                .Setup(repo => repo.DeleteAsync(1))
                .ReturnsAsync(true);

            var service = new PatientService(mockRepository.Object);

            // Act
            var result = await service.DeletePatientAsync(1);

            // Assert
            Assert.True(result);
        }

    }
}
