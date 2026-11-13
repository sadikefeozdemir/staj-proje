using EgitimPortali.API.DTOs;
using EgitimPortali.API.Services;
using EgitimPortali.Core;
using EgitimPortali.Core.Models;
using EgitimPortali.Core.Repositories;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace EgitimPortali.Tests
{
    public class EventServiceTests
    {
        private readonly ITestOutputHelper _output;

        public EventServiceTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public async Task EtkinlikAramaTesti_GecerliKelime_IlgiliKayitlariDonmeli()
        {
            var mockRepo = new Mock<IEventRepository>();
            var sahteEtkinlikler = new List<Event>
            {
                new Event { Id = 1, Title = "Git ve GitHub Eğitimi", CategoryId = 1, Category = new Category { Name = "Yazılım" } }
            };

            mockRepo.Setup(repo => repo.TumEtkinlikleriGetirAsync(
                "Git", null, null, null, "date", "asc", 1, 10))
                .ReturnsAsync((sahteEtkinlikler, 1)); 

            var logger = NullLogger<EventService>.Instance;
            var service = new EventService(mockRepo.Object, logger);

            var sonuc = await service.TumEtkinlikleriGetirAsync(
                search: "Git", categoryId: null, fromDate: null, toDate: null,
                sortBy: "date", sortOrder: "asc", page: 1, pageSize: 10);

            _output.WriteLine($"Toplam {sonuc.TotalRecords} etkinlik bulundu.");

            Assert.NotNull(sonuc);
            Assert.Equal(1, sonuc.TotalRecords);
            Assert.Contains("Git", sonuc.Data[0].Title);
        }

        [Fact]
        public async Task EtkinlikArama_OlmayanKelimeGirilirse_BosListeDonmeli()
        {
            var mockRepo = new Mock<IEventRepository>();

            mockRepo.Setup(repo => repo.TumEtkinlikleriGetirAsync(
                "xyz123", null, null, null, "date", "asc", 1, 10))
                .ReturnsAsync((new List<Event>(), 0));

            var logger = NullLogger<EventService>.Instance;
            var service = new EventService(mockRepo.Object, logger);

            var sonuc = await service.TumEtkinlikleriGetirAsync(
                search: "xyz123", categoryId: null, fromDate: null, toDate: null,
                sortBy: "date", sortOrder: "asc", page: 1, pageSize: 10);

            _output.WriteLine("Sonuç: Sistem çökmedi ve beklendiği gibi boş liste döndü!");

            Assert.NotNull(sonuc);
            Assert.Empty(sonuc.Data);
            Assert.Equal(0, sonuc.TotalRecords);
        }

        [Fact]
        public async Task KategoriFiltresi_DogruCalismali()
        {
            var mockRepo = new Mock<IEventRepository>();
            var sahteEtkinlikler = new List<Event>
            {
                new Event { Id = 2, Title = ".NET Core Bootcamp", CategoryId = 1, Category = new Category { Name = "Yazılım" } }
            };

            mockRepo.Setup(repo => repo.TumEtkinlikleriGetirAsync(
                null, 1, null, null, "date", "asc", 1, 10))
                .ReturnsAsync((sahteEtkinlikler, 1));

            var logger = NullLogger<EventService>.Instance;
            var service = new EventService(mockRepo.Object, logger);

            var sonuc = await service.TumEtkinlikleriGetirAsync(
                search: null, categoryId: 1, fromDate: null, toDate: null,
                sortBy: "date", sortOrder: "asc", page: 1, pageSize: 10);

            Assert.NotNull(sonuc);
            Assert.True(sonuc.TotalRecords > 0);
            Assert.Equal("Yazılım", sonuc.Data[0].CategoryName);
        }

        [Fact]
        public async Task EtkinlikArama_TarihFiltresi_SadeceIlgiliTarihtekileriGetirmeli()
        {
            var bugun = DateTime.UtcNow;
            var ucGunSonrasi = bugun.AddDays(3);

            var mockRepo = new Mock<IEventRepository>();
            var sahteEtkinlikler = new List<Event>
            {
                new Event { Id = 3, Title = "Yapay Zeka Zirvesi", StartDate = bugun.AddDays(1) }
            };

            mockRepo.Setup(repo => repo.TumEtkinlikleriGetirAsync(
                null, null, bugun, ucGunSonrasi, "date", "asc", 1, 10))
                .ReturnsAsync((sahteEtkinlikler, 1));

            var logger = NullLogger<EventService>.Instance;
            var service = new EventService(mockRepo.Object, logger);

            var sonuc = await service.TumEtkinlikleriGetirAsync(
                search: null, categoryId: null, fromDate: bugun, toDate: ucGunSonrasi,
                sortBy: "date", sortOrder: "asc", page: 1, pageSize: 10);

            _output.WriteLine($"Filtre Aralığı: {bugun:dd.MM.yyyy} - {ucGunSonrasi:dd.MM.yyyy}");

            Assert.NotNull(sonuc);
            Assert.Equal(1, sonuc.TotalRecords);
            Assert.All(sonuc.Data, e => Assert.True(e.StartDate >= bugun && e.StartDate <= ucGunSonrasi));
        }
    }
}