using Xunit;
using src.Models;
using src.Validation;
using src.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TravelPlanner.Tests;

public class PlaceTests
{
    // Тест з правильними даними
    [Fact]
    public void IsValid_CorrectData_ReturnsTrue()
    {
        // Arrange
        var place = new Place { Name = "Ейфелева вежа", City = "Париж", Notes = "Красиво" };
        
        // Act
        bool result = PlaceValidator.IsValid(place);
        
        // Assert
        Assert.True(result);
    }

    // Ще один тест з правильними даними 
    [Fact]
    public void IsValid_CorrectDataWithoutNotes_ReturnsTrue()
    {
        var place = new Place { Name = "Колізей", City = "Рим" };
        bool result = PlaceValidator.IsValid(place);
        Assert.True(result);
    }

    //  Тест з неправильними даними 
    [Fact]
    public void IsValid_EmptyCity_ReturnsFalse()
    {
        var place = new Place { Name = "Храм", City = "" };
        bool result = PlaceValidator.IsValid(place);
        Assert.False(result);
    }

    // Тест з неправильними даними 
    [Fact]
    public void IsValid_NameWithOnlySpaces_ReturnsFalse()
    {
        var place = new Place { Name = "   ", City = "Київ" };
        bool result = PlaceValidator.IsValid(place);
        Assert.False(result);
    }

    //Тест сортування 
    [Fact]
    public void GetSortedPlaces_ReturnsPlacesSortedByCity()
    {
        // Arrange
        PlaceStore.Places.Clear(); // Очищаємо перед тестом
        PlaceStore.Places.Add(new Place { Name = "A", City = "Львів" });
        PlaceStore.Places.Add(new Place { Name = "B", City = "Київ" });
        PlaceStore.Places.Add(new Place { Name = "C", City = "Одеса" });

        // Act
        var sorted = PlaceStore.GetSortedPlaces();

        // Assert
        Assert.Equal("Київ", sorted[0].City);
        Assert.Equal("Львів", sorted[1].City);
        Assert.Equal("Одеса", sorted[2].City);
    }
}