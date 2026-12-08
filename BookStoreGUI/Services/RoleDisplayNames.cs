namespace BookStoreGUI.Services
{
    public static class RoleDisplayNames
    {
        private static readonly Dictionary<string, string> Names =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["owner_role"] = "Администратор",

                ["hr_manager_role"] = "Менеджер по кадрам",

                ["merchandiser_role"] = "Товаровед",

                ["sales_manager_role"] = "Менеджер по продажам",

                ["read_only_role"] = "Гость"
            };

        public static string Translate(string? role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return "Без роли";

            var normalized = role.Trim();
            return Names.TryGetValue(normalized, out var displayName)
                ? displayName
                : normalized;
        }
    }
}
