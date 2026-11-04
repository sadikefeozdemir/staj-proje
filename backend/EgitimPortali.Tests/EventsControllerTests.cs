using EgitimPortali.API.Controllers;
using EgitimPortali.API.Services;
using EgitimPortali.API.DTOs;
using EgitimPortali.Core;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace EgitimPortali.Tests
{
    public class EventsControllerTests
    {
        private readonly ITestOutputHelper _output;

        public EventsControllerTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public async Task EtkinlikKayitVarsa_OkDonmeli()
        {
            _output.WriteLine("Birim test başlatılıyor: IEventService mock nesnesi oluşturuluyor.");

            var mockService = new Mock<IEventService>();

            var sahteListe = new List<EventListDto>
            {
                new EventListDto { Id = 1, Title = "Backend Geliştirme Eğitimi" }
            };

            var sahteSonuc = new PagedResponse<EventListDto>(sahteListe, 1, 20, 1);

            mockService
                .Setup(service => service.TumEtkinlikleriGetirAsync(
                    It.IsAny<string>(), It.IsAny<int?>(),
                    It.IsAny<DateTime?>(), It.IsAny<DateTime?>(),
                    It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(sahteSonuc);

            var controller = new EventsController(mockService.Object);

            _output.WriteLine("EventsController.GetTumEtkinlikler metodu çağrılıyor...");
            var sonuc = await controller.GetTumEtkinlikler(null, null, null, null, "date", "asc", 1, 20);

            var actionResult = Assert.IsType<ActionResult<PagedResponse<EventListDto>>>(sonuc);
            var donenVeri = actionResult.Value ?? (actionResult.Result as OkObjectResult)?.Value as PagedResponse<EventListDto>;

            Assert.NotNull(donenVeri);

            _output.WriteLine($"API yanıtı doğrulandı. Toplam Kayıt: {donenVeri.TotalRecords}, Etkinlik Başlığı: {donenVeri.Data[0].Title}");

            Assert.Equal(1, donenVeri.TotalRecords);
            Assert.Equal("Backend Geliştirme Eğitimi", donenVeri.Data[0].Title);

            _output.WriteLine("Test başarıyla tamamlandı.");
        }
    }
}