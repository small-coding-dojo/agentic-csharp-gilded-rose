using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    IList<Item> Items;

    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
    }

    public void UpdateQuality()
    {
        for (var i = 0; i < Items.Count; i++)
        {
            UpdateItem(Items[i]);
        }
    }

    private void UpdateItem(Item item)
    {
        if (item.Name == "Aged Brie")
            UpdateAgedBrie(item);
        else if (item.Name == "Backstage passes to a TAFKAL80ETC concert")
            UpdateBackstagePass(item);
        else if (item.Name != "Sulfuras, Hand of Ragnaros")
            UpdateNormalItem(item);

        if (item.Name != "Sulfuras, Hand of Ragnaros")
            item.SellIn = item.SellIn - 1;

        if (item.SellIn < 0)
        {
            if (item.Name == "Aged Brie")
                IncreaseQuality(item);
            else if (item.Name == "Backstage passes to a TAFKAL80ETC concert")
                item.Quality = 0;
            else if (item.Name != "Sulfuras, Hand of Ragnaros")
                DecreaseQuality(item);
        }
    }

    private void UpdateNormalItem(Item item)
    {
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
            item.Quality = item.Quality + 1;
    }

    private void DecreaseQuality(Item item)
    {
        if (item.Quality > 0)
            item.Quality = item.Quality - 1;
    }
}
