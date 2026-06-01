using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    private const string AgedBrie = "Aged Brie";
    private const string BackstagePass = "Backstage passes to a TAFKAL80ETC concert";
    private const string Sulfuras = "Sulfuras, Hand of Ragnaros";
    private const string Conjured = "Conjured Mana Cake";

    IList<Item> Items;

    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
    }

    public void UpdateQuality()
    {
        foreach (var item in Items)
        {
            UpdateItem(item);
        }
    }

    private void UpdateItem(Item item)
    {
        if (item.Name == AgedBrie)
            UpdateAgedBrie(item);
        else if (item.Name == BackstagePass)
            UpdateBackstagePass(item);
        else if (item.Name == Conjured)
            UpdateConjured(item);
        else if (item.Name != Sulfuras)
            UpdateNormalItem(item);

        if (item.Name != Sulfuras)
            item.SellIn--;

        if (item.SellIn < 0)
        {
            if (item.Name == AgedBrie)
                IncreaseQuality(item);
            else if (item.Name == BackstagePass)
                item.Quality = 0;
            else if (item.Name == Conjured)
            {
                DecreaseQuality(item);
                DecreaseQuality(item);
            }
            else if (item.Name != Sulfuras)
                DecreaseQuality(item);
        }
    }

    private void UpdateNormalItem(Item item)
    {
        DecreaseQuality(item);
    }

    private void UpdateConjured(Item item)
    {
        DecreaseQuality(item);
        DecreaseQuality(item);
    }

    private void UpdateAgedBrie(Item item)
    {
        IncreaseQuality(item);
    }

    private void UpdateBackstagePass(Item item)
    {
        IncreaseQuality(item);

        if (item.SellIn < 11)
            IncreaseQuality(item);

        if (item.SellIn < 6)
            IncreaseQuality(item);
    }

    private void IncreaseQuality(Item item)
    {
        if (item.Quality < 50)
            item.Quality++;
    }

    private void DecreaseQuality(Item item)
    {
        if (item.Quality > 0)
            item.Quality--;
    }
}
