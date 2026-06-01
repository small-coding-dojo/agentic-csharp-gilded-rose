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
            {
                if (item.Quality < 50)
                    item.Quality = item.Quality + 1;
            }
            else if (item.Name == "Backstage passes to a TAFKAL80ETC concert")
            {
                item.Quality = item.Quality - item.Quality;
            }
            else if (item.Name != "Sulfuras, Hand of Ragnaros")
            {
                if (item.Quality > 0)
                    item.Quality = item.Quality - 1;
            }
        }
    }

    private void UpdateNormalItem(Item item)
    {
        if (item.Quality > 0)
            item.Quality = item.Quality - 1;
    }

    private void UpdateAgedBrie(Item item)
    {
        if (item.Quality < 50)
            item.Quality = item.Quality + 1;
    }

    private void UpdateBackstagePass(Item item)
    {
        if (item.Quality < 50)
        {
            item.Quality = item.Quality + 1;

            if (item.SellIn < 11)
            {
                if (item.Quality < 50)
                    item.Quality = item.Quality + 1;
            }

            if (item.SellIn < 6)
            {
                if (item.Quality < 50)
                    item.Quality = item.Quality + 1;
            }
        }
    }
}
