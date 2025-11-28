namespace deberes3
{
    using System;

    //1:
    class Website
    {
        //private
        private string siteName;
        private string siteUrl;
        private string description;
        private string ipAddress;

        public void InputData()
        {
            Console.Write("enter site name: ");
            siteName = Console.ReadLine();

            Console.Write("enter site url: ");
            siteUrl = Console.ReadLine();

            Console.Write("enter site description: ");
            description = Console.ReadLine();

            Console.Write("enter ip address: ");
            ipAddress = Console.ReadLine();
        }

        public void DisplayData()
        {
            Console.WriteLine("\n website information ");
            Console.WriteLine($"site name: {siteName}");
            Console.WriteLine($"site url: {siteUrl}");
            Console.WriteLine($"description: {description}");
            Console.WriteLine($"ip address: {ipAddress}");
        }
        public string GetSiteName()
        {
            return siteName;
        }

        public string GetSiteUrl()
        {
            return siteUrl;
        }

        public string GetDescription()
        {
            return description;
        }

        public string GetIpAddress()
        {
            return ipAddress;
        }
        public void SetSiteName(string name)
        {
            siteName = name;
        }

        public void SetSiteUrl(string url)
        {
            siteUrl = url;
        }

        public void SetDescription(string desc)
        {
            description = desc;
        }

        public void SetIpAddress(string ip)
        {
            ipAddress = ip;
        }
    }

    //2
    class Magazine
    {
        //priate 
        private string magazineName;
        private int foundationYear;
        private string description;
        private string contactPhone;
        private string contactEmail;

        //metod
        public void InputData()
        {
            Console.Write("enter magazine name: ");
            magazineName = Console.ReadLine();

            Console.Write("enter foundation year: ");
            foundationYear = int.Parse(Console.ReadLine());

            Console.Write("enter magazine description: ");
            description = Console.ReadLine();

            Console.Write("enter contact phone: ");
            contactPhone = Console.ReadLine();

            Console.Write("enter contact email: ");
            contactEmail = Console.ReadLine();
        }

        public void DisplayData()
        {
            Console.WriteLine("\n magazine information ");
            Console.WriteLine($"magazine name: {magazineName}");
            Console.WriteLine($"foundation year: {foundationYear}");
            Console.WriteLine($"description: {description}");
            Console.WriteLine($"contact phone: {contactPhone}");
            Console.WriteLine($"contact email: {contactEmail}");
        }
        public string GetMagazineName()
        {
            return magazineName;
        }

        public int GetFoundationYear()
        {
            return foundationYear;
        }

        public string GetDescription()
        {
            return description;
        }

        public string GetContactPhone()
        {
            return contactPhone;
        }

        public string GetContactEmail()
        {
            return contactEmail;
        }

        public void SetMagazineName(string name)
        {
            magazineName = name;
        }

        public void SetFoundationYear(int year)
        {
            foundationYear = year;
        }

        public void SetDescription(string desc)
        {
            description = desc;
        }

        public void SetContactPhone(string phone)
        {
            contactPhone = phone;
        }

        public void SetContactEmail(string email)
        {
            contactEmail = email;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== website class demonstration ===");
            Website myWebsite = new Website();

            Console.WriteLine("\nenter website data:");
            myWebsite.InputData();

            myWebsite.DisplayData();

            Console.WriteLine("\n accessing individual fields ");
            Console.WriteLine($"site name via getter: {myWebsite.GetSiteName()}");
            Console.WriteLine($"site url via getter: {myWebsite.GetSiteUrl()}");

            Console.WriteLine("\n modifying fields ");
            myWebsite.SetDescription("updated description for the website");
            Console.WriteLine("updated description using setter method");
            myWebsite.DisplayData();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            Console.WriteLine("class demonstration ");
            Magazine myMagazine = new Magazine();

            Console.WriteLine("\nenter magazine data:");
            myMagazine.InputData();

            myMagazine.DisplayData();

            //access individual fields
            Console.WriteLine("\n--- accessing individual fields ---");
            Console.WriteLine($"magazine name via getter: {myMagazine.GetMagazineName()}");
            Console.WriteLine($"foundation year via getter: {myMagazine.GetFoundationYear()}");
            Console.WriteLine($"contact email via getter: {myMagazine.GetContactEmail()}");

            //modify fields
            Console.WriteLine("\n modifying fields ");
            myMagazine.SetContactPhone("+380123456789");
            myMagazine.SetContactEmail("new_email@example.com");
            Console.WriteLine("updated contact information using setter methods");
            myMagazine.DisplayData();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            Console.WriteLine("demonstration ");

            //make new (2) websait 
            Website secondWebsite = new Website();
            secondWebsite.SetSiteName("Google");
            secondWebsite.SetSiteUrl("https://www.google.com");
            secondWebsite.SetDescription("popular search engine");
            secondWebsite.SetIpAddress("8.8.8.8");
            secondWebsite.DisplayData();

            //make new (2) shop
            Magazine secondMagazine = new Magazine();
            secondMagazine.SetMagazineName("National Geographic");
            secondMagazine.SetFoundationYear(1888);
            secondMagazine.SetDescription("popular science magazine");
            secondMagazine.SetContactPhone("not available");
            secondMagazine.SetContactEmail("contact@natgeo.com");
            secondMagazine.DisplayData();
        }
    }
}
