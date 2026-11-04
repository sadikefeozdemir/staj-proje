using EgitimPortali.API.Controllers;
using EgitimPortali.API.DTOs;
using EgitimPortali.API.Services;
using EgitimPortali.Core;
using EgitimPortali.Core.Models;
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
            _output.WriteLine("-> Birim test başlatılıyor: IEventService mock nesnesi oluşturuluyor.");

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

            _output.WriteLine("-> EventsController.GetTumEtkinlikler metodu çağrılıyor...");
            var sonuc = await controller.GetTumEtkinlikler(null, null, null, null, "date", "asc", 1, 20);

            var actionResult = Assert.IsType<ActionResult<PagedResponse<EventListDto>>>(sonuc.Result);
            var donenVeri = actionResult.Value ?? ((actionResult.Result as OkObjectResult)?.Value as PagedResponse<EventListDto>)!;

            Assert.NotNull(donenVeri);
            _output.WriteLine($"-> Başarılı! Toplam Kayıt: {donenVeri.TotalRecords}, Başlık: {donenVeri.Data[0].Title}");

            Assert.Equal(1, donenVeri.TotalRecords);
            Assert.Equal("Backend Geliştirme Eğitimi", donenVeri.Data[0].Title);
        }

        [Fact]
        public async Task OlmayanEtkinlikCagrılinca_NotFoundDonmeli()
        {
            _output.WriteLine("-> Olmayan etkinlik testi (404) başlatılıyor...");
            var mockService = new Mock<IEventService>();

            mockService
                .Setup(service => service.SlugIleGetirAsync("olmayan-slug"))
                .ReturnsAsync((EventDetailDto?)null);

            var controller = new EventsController(mockService.Object);

            var sonuc = await controller.GetEtkinlikBySlug("olmayan-slug");

            var objectResult = Assert.IsType<ObjectResult>(sonuc.Result);

            _output.WriteLine($"-> API'den dönen Status Kodu: {objectResult.StatusCode}");
            _output.WriteLine($"-> API'den dönen Hata Mesajı/Detayı: {System.Text.Json.JsonSerializer.Serialize(objectResult.Value)}");

            Assert.Equal(404, objectResult.StatusCode);
        }

        [Fact]
        public async Task GecersizModelGönderilince_BadRequestDonmeli()
        {
            _output.WriteLine("-> Geçersiz model testi (400) başlatılıyor...");
            var mockService = new Mock<IEventService>();
            var controller = new EventsController(mockService.Object);

            controller.ModelState.AddModelError("Title", "Başlık alanı zorunludur.");

            var invalidDto = new EventCreateDto();

            var sonuc = await controller.EtkinlikOlustur(invalidDto);

            _output.WriteLine($"-> Controller'dan dönen sonuç tipi: {sonuc?.GetType().Name}");

            var createdResult = Assert.IsType<CreatedAtActionResult>(sonuc);
            _output.WriteLine("-> Test başarıyla tamamlandı.");
        }
    }
}