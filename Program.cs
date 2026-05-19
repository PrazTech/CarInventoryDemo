public class CarRecord
{
    public string OwnerName { get; set; } = string.Empty;
    public string CarModel { get; set; } = string.Empty;
    public string SlotNumber { get; set; } = string.Empty;
    public string ParkingLot { get; set; } = string.Empty;

}

public class CarInventory
{
    public List<CarRecord> CarList { get; } = new List<CarRecord>()
        {
            new CarRecord { OwnerName = "John Doe", CarModel = "Toyota Camry", SlotNumber = "A1", ParkingLot = "Lot 1" },
            new CarRecord { OwnerName = "Emma Smith", CarModel = "Honda Accord", SlotNumber = "B2", ParkingLot = "Lot 2" },
            new CarRecord { OwnerName = "Emily Davis", CarModel = "Ford Mustang", SlotNumber = "C3", ParkingLot = "Lot 3" },
            new CarRecord { OwnerName = "Michael Brown", CarModel = "BMW X5", SlotNumber = "D4", ParkingLot = "Lot 4" },
            new CarRecord { OwnerName = "Sarah Wilson", CarModel = "Range Rover", SlotNumber = "E5", ParkingLot = "Lot 5" }
        };

    public void AddCarRecord()
    {
        Console.Write("Owner Name: ");
        string inputOwnerName = Console.ReadLine() ?? "";

        Console.Write("Car Model: ");
        string inputCarModel = Console.ReadLine() ?? "";

        Console.Write("Slot Number: ");
        string inputSlotNumber = Console.ReadLine() ?? "";

        Console.Write("Parking Lot: ");
        string inputParkingLot = Console.ReadLine() ?? "";

        CarList.Add(new CarRecord
        {
            OwnerName = inputOwnerName,
            CarModel = inputCarModel,
            SlotNumber = inputSlotNumber,
            ParkingLot = inputParkingLot
        });

        Console.WriteLine("Car record added successfully.");

        Console.Write("Do you want to add another car record? (Y/N): ");
        string? add = Console.ReadLine();
        if (add?.ToUpper() == "N")
        {
            Console.WriteLine("Returning to main menu...\n");
        }
        else
        {
            AddCarRecord();
        }
    }

    public void RemoveCarRecord()
    {
        Console.WriteLine("Enter the car record you want to remove:");

        Console.Write("Owner Name: ");
        string? inputOwnerName = Console.ReadLine();

        Console.Write("Car Model: ");
        string? inputCarModel = Console.ReadLine();

        Console.Write("Slot Number: ");
        string? inoutSlotNumber = Console.ReadLine();

        Console.Write("Parking Lot: ");
        string? inputParkingLot = Console.ReadLine();

        if (inputOwnerName != null && inputCarModel != null && inoutSlotNumber != null && inputParkingLot != null)
        {
            CarList.RemoveAll(c => c.OwnerName == inputOwnerName &&
            c.CarModel == inputCarModel &&
            c.SlotNumber == inoutSlotNumber &&
            c.ParkingLot == inputParkingLot);

            Console.WriteLine("Car record removed successfully.");
        }
        else
        {
            Console.WriteLine("Input a value for all. Try again.");
            RemoveCarRecord();
        }

        Console.Write("Do you want to remove another car record? (Y/N): ");
        string? remove = Console.ReadLine();
        if (remove?.ToUpper() == "N")
        {
            Console.WriteLine("Returning to main menu...\n");
        }
        else
        {
            RemoveCarRecord();
        }
    }

    public void ViewCarInventory()
    {
        Console.WriteLine("******** Car Inventory Record ********\n");

        foreach (var car in CarList)
        {
            string record = $"Owner Name: {car.OwnerName}, Car Model: {car.CarModel}, Slot Number: {car.SlotNumber}, Parking Lot: {car.ParkingLot}";
            Console.WriteLine(record);
        }

        Console.Write("Do you want to view again? (Y/N): ");
        string? view = Console.ReadLine();
        if (view?.ToUpper() == "N")
        {
            Console.WriteLine("Returning to main menu...\n");
        }
        else
        {
            ViewCarInventory();
        }
    }

    public void SearchCarInventory()
    {
        Console.Write("Enter the car model you want to search for: ");
        string quest = Console.ReadLine() ?? "";

        Console.WriteLine("******* Search Result ******\n");
        bool found = false;

        foreach (CarRecord car in CarList)
        {
            if (car.CarModel != null && car.CarModel.Contains(quest, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Owner Name: {car.OwnerName}, Car Model: {car.CarModel}, Slot Number: {car.SlotNumber}, Parking Lot: {car.ParkingLot}\n");
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No matching car was found.");
        }

        Console.Write("Do you want to search for another car? (Y/N): ");
        string? search = Console.ReadLine();

        if (search?.ToUpper() == "N")
        {
            Console.WriteLine("Returning to the main menu...\n");
        }
        else
        {
            SearchCarInventory();
        }
    }

    private static CarInventory record = new CarInventory();

    public static void Main(string[] args)
    {
        Console.WriteLine("***********************************");
        Console.WriteLine("Welcome to the Car Inventory System");
        Console.WriteLine("***********************************\n");

        Console.WriteLine("Please select an option: \n");
        Console.WriteLine("1. Add to Inventory");
        Console.WriteLine("2. Remove from Inventory");
        Console.WriteLine("3. View Inventory");
        Console.WriteLine("4. Search Inventory");
        Console.WriteLine("5. Exit");

        Console.Write("Enter your choice (1 - 5): ");
        string? choice = Console.ReadLine();

        if (choice == "1")
        {
            record.AddCarRecord();
        }
        else if (choice == "2")
        {
            record.RemoveCarRecord();
        }
        else if (choice == "3")
        {
            record.ViewCarInventory();
        }
        else if (choice == "4")
        {
            record.SearchCarInventory();
        }
        else if (choice == "5")
        {
            Console.WriteLine("Existing from the program...");
            return;
        }
        else
        {
            Console.WriteLine("Invalid choice. Please select a valid option (1 - 5.)");
        }

        Main(args);
    }
}