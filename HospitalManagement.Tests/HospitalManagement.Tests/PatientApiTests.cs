
using System.Net;
using System.Net.Http.Json;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace HospitalManagement.Tests
{
    public class PatientApiTests :
    IClassFixture<HospitalApiFactory>
    {
        private readonly HttpClient _client;

        public PatientApiTests(HospitalApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Patient_CRUD_Operations_WorkSuccessfully()
        {
            // 1. CREATE
            var createDto = new CreatePatientDto
            {
                Name = "John",
                Age = 30,
                Gender = "Male",
                PhoneNumber = "9876543210"
            };

            var createResponse =
                await _client.PostAsJsonAsync(
                    "/api/Patients", createDto);

            Assert.Equal(
                HttpStatusCode.Created,
                createResponse.StatusCode);

            var createdPatient =
                await createResponse.Content
                    .ReadFromJsonAsync<PatientResponseDto>();

            Assert.NotNull(createdPatient);

            int patientId = createdPatient.PatientId;

            // 2. GET BY ID
            var getResponse =
                await _client.GetAsync(
                    $"/api/Patients/{patientId}");

            Assert.Equal(
                HttpStatusCode.OK,
                getResponse.StatusCode);

            var patient =
                await getResponse.Content
                    .ReadFromJsonAsync<PatientResponseDto>();

            Assert.NotNull(patient);
            Assert.Equal("John", patient.Name);

            // 3. GET ALL
            var getAllResponse =
                await _client.GetAsync("/api/Patients");

            Assert.Equal(
                HttpStatusCode.OK,
                getAllResponse.StatusCode);

            var patients =
                await getAllResponse.Content
                    .ReadFromJsonAsync<List<PatientResponseDto>>();

            Assert.NotNull(patients);
            Assert.Contains(
                patients,
                p => p.PatientId == patientId);

            // 4. UPDATE
            var updateDto = new UpdatePatientDto
            {
                Name = "John Updated",
                Age = 31,
                Gender = "Male",
                PhoneNumber = "9876543210"
            };

            var updateResponse =
                await _client.PutAsJsonAsync(
                    $"/api/Patients/{patientId}",
                    updateDto);

            Assert.Equal(
                HttpStatusCode.OK,
                updateResponse.StatusCode);

            var updatedPatient =
                await updateResponse.Content
                    .ReadFromJsonAsync<PatientResponseDto>();

            Assert.NotNull(updatedPatient);
            Assert.Equal("John Updated", updatedPatient.Name);

            // 5. DELETE
            var deleteResponse =
                await _client.DeleteAsync(
                    $"/api/Patients/{patientId}");

            Assert.Equal(
                HttpStatusCode.OK,
                deleteResponse.StatusCode);

            // VERIFY DELETION
            var verifyResponse =
                await _client.GetAsync(
                    $"/api/Patients/{patientId}");

            Assert.Equal(
                HttpStatusCode.NotFound,
                verifyResponse.StatusCode);
        }

        [Fact]
        public async Task GetPatientById_WhenNotFound_Returns404()
        {
            // Act
            var response = await _client.GetAsync("/api/Patients/99999");

            // Assert
            Assert.Equal(
                HttpStatusCode.NotFound,
                response.StatusCode);
        }
    }
}
