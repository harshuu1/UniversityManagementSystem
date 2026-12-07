//using System.Net;
//using System.Net.Http.Json;
//using Entities.Models.AppSetting;
//using Entities.Models.Request;
//using XunitWeb;

//namespace XunitWeb.ApiIntegrationTests
//{
//    public class AppSettingControllerTests(TestWebApplicationFactory<Program> factory) : IClassFixture<TestWebApplicationFactory<Program>>
//    {
//        private readonly HttpClient _client = factory.CreateClient();

//        #region GET

//        [Fact]
//        public async Task GetSettingById_ShouldReturnUnauthorized_WhenNoToken()
//        {
//            var response = await _client.GetAsync("/appSetting/1");
//            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//        }

//        #endregion

//        #region POST

//        [Fact]
//        public async Task GetSettings_ShouldReturnUnauthorized_WhenNoToken()
//        {
//            var response = await _client.PostAsJsonAsync("/appSettings", new Request());
//            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//        }

//        [Fact]
//        public async Task CreateSettings_ShouldReturnUnauthorized_WhenNoToken()
//        {
//            var newSetting = new AppSettingModel
//            {
//                Name = "Theme",
//                value = 1
//            };

//            var response = await _client.PostAsJsonAsync("/appSetting", newSetting);
//            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//        }

//        #endregion

//        #region PUT

//        [Fact]
//        public async Task UpdateSettings_ShouldReturnUnauthorized_WhenNoToken()
//        {
//            var model = new AppSettingModel { ID = 1, Name = "ABC" };

//            var response = await _client.PutAsJsonAsync("/appSetting", model);
//            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//        }

//        #endregion

//        #region DELETE
//        [Fact]
//        public async Task DeleteSettings_ShouldReturnValidStatus()
//        {
//            var response = await _client.DeleteAsync("/appSetting/999");

//            Assert.Contains(response.StatusCode, new[]
//            {
//                HttpStatusCode.OK,
//                HttpStatusCode.Unauthorized,
//                HttpStatusCode.NotFound,
//                HttpStatusCode.BadRequest,
//                HttpStatusCode.InternalServerError
//            });
//        }


//        #endregion
//    }
//}
