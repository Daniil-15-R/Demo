using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Demo.Pages
{
    public partial class PartnerPage : Page
    {
        public PartnerPage()
        {
            InitializeComponent();
            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                using (var context = new Entities())
                {
                    var partnersQuery = from partner in context.Partners
                                        join type in context.Type_partners
                                            on partner.Type_partners equals type.ID
                                        select new
                                        {
                                            partner.ID,
                                            Type = type.Type_partners1,
                                            Name = partner.Name_partners,
                                            Director = partner.Director,
                                            Phone = partner.Phone_partners,
                                            partner.Rating,
                                            PartnerProducts = partner.Partner_products
                                        };

                    var partnersList = partnersQuery.ToList();
                    var result = new List<dynamic>();

                    foreach (var p in partnersList)
                    {
                        int totalSold = p.PartnerProducts.Sum(pp => pp.Count_product);
                        var partnerInfo = new
                        {
                            p.ID,
                            p.Type,
                            p.Name,
                            p.Director,
                            p.Phone,
                            p.Rating,
                            DiscountPercentage = CalculateDiscount(totalSold)
                        } as dynamic;

                        result.Add(partnerInfo);
                    }
                    PartnersList.ItemsSource = result;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int CalculateDiscount(int totalSold)
        {
            if (totalSold >= 300000)
                return 15;
            if (totalSold >= 50000)
                return 10;
            if (totalSold >= 10000)
                return 5;
            return 0;
        }
    }
}