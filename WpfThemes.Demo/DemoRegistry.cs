using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Controls;

namespace WpfThemes.Demo
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class DemoAttribute : Attribute
    {
        public string Category { get; }
        public string Title { get; }
        public int Order { get; }
        public DemoAttribute(string category, string title, int order = 0)
        {
            Category = category;
            Title = title;
            Order = order;
        }
    }

    public sealed class DemoItem
    {
        public string Category { get; set; }
        public string Title { get; set; }
        public int Order { get; set; }
        public Type PageType { get; set; }
        public override string ToString() => Title;
    }

    /// <summary>
    /// Auto-discovers every UserControl in this assembly decorated with [Demo(...)] and exposes them
    /// grouped by category. To add a new demo: create a UserControl under Pages/, slap [Demo("Cat","Title")]
    /// on its class, done — it shows up in the nav automatically.
    /// </summary>
    public static class DemoRegistry
    {
        public static IReadOnlyList<DemoItem> All { get; } = Discover();

        public static IEnumerable<IGrouping<string, DemoItem>> Grouped()
            => All.OrderBy(d => d.Category).ThenBy(d => d.Order).ThenBy(d => d.Title)
                  .GroupBy(d => d.Category);

        private static List<DemoItem> Discover()
        {
            var list = new List<DemoItem>();
            foreach (var t in Assembly.GetExecutingAssembly().GetTypes())
            {
                if (!typeof(UserControl).IsAssignableFrom(t)) continue;
                var attr = t.GetCustomAttribute<DemoAttribute>();
                if (attr == null) continue;
                list.Add(new DemoItem
                {
                    Category = attr.Category,
                    Title = attr.Title,
                    Order = attr.Order,
                    PageType = t
                });
            }
            return list;
        }
    }
}
