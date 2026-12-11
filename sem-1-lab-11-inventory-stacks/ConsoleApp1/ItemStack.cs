using System;
using System.Collections.Generic;

public class ItemStack
{
    public string Item { get; private set; }
    public int Count { get; private set; }

    public ItemStack(string item, int count)
        : this(item, count, false)
    {
    }

    private ItemStack(string item, int count, bool allowEmpty)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new ArgumentException("Название предмета не может быть пустым.");
        if (count < 0 || (!allowEmpty && count == 0))
            throw new ArgumentOutOfRangeException(nameof(count));
        Item = item;
        Count = count;
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 0 || parts > Count)
            throw new ArgumentOutOfRangeException(nameof(parts), "Количество частей должно быть от 1 до количества предметов.");

        List<ItemStack> result = new List<ItemStack>();
        int each = Count / parts;
        int remainder = Count % parts;
        for (int i = 0; i < parts; i++)
        {
            int amount = each;
            if (i < remainder)
                amount++;
            result.Add(new ItemStack(Item, amount));
        }
        return result;
    }

    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first == null || second == null)
            throw new ArgumentNullException("Нельзя объединить пустую ссылку на стопку.");
        if (!string.Equals(first.Item, second.Item, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Можно объединять только одинаковые предметы.");
        return new ItemStack(first.Item, checked(first.Count + second.Count), true);
    }

    public static ItemStack operator -(ItemStack stack, int amount)
    {
        if (stack == null)
            throw new ArgumentNullException(nameof(stack));
        if (amount < 0 || amount > stack.Count)
            throw new ArgumentOutOfRangeException(nameof(amount));
        return new ItemStack(stack.Item, stack.Count - amount, true);
    }

    public static ItemStack operator -(ItemStack first, ItemStack second)
    {
        if (first == null || second == null)
            throw new ArgumentNullException("Стопка не указана.");
        if (!string.Equals(first.Item, second.Item, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Нельзя вычитать разные предметы.");
        if (second.Count > first.Count)
            throw new InvalidOperationException("В первой стопке недостаточно предметов.");
        return new ItemStack(first.Item, first.Count - second.Count, true);
    }

    public static bool operator ==(ItemStack first, ItemStack second)
    {
        if (ReferenceEquals(first, second)) return true;
        if (first is null || second is null) return false;
        return first.Count == second.Count &&
            string.Equals(first.Item, second.Item, StringComparison.OrdinalIgnoreCase);
    }

    public static bool operator !=(ItemStack first, ItemStack second)
    {
        return !(first == second);
    }

    public override bool Equals(object obj)
    {
        return this == obj as ItemStack;
    }

    public override int GetHashCode()
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(Item) * 397 ^ Count;
    }

    public override string ToString()
    {
        return Item + " x" + Count;
    }
}
