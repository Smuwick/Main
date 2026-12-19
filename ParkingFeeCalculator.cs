using System;

class ParkingFeeCalculator
{
    
    static void Main(string[] args)
    
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        const decimal carRate =          2.00m;
        const decimal motorcycleRate =   1.00m;
        const decimal busRate =          5.00m;
        const decimal truckRate =        7.00m;
        decimal discount;
        const decimal freeParkingTime = 15m;                    // 15 წუთი უფასო პარკირება 
        const decimal saturdaySundayDiscount = 0.5m;            // 50% ფასდაკლება შაბათ-კვირას 
        const decimal regularCustomerDiscount = 0.1m;           // 10% ფასდაკლება რეგულარული მომხმარებლისთვის 
        const decimal electricVehicleDiscount = 0.15m;          // 15% ფასდაკლება ელექტრო მანქანებისთვის 
        const decimal maxDiscount = 0.7m;                       // 70% მაქსიმალური ფასდაკლება
        const decimal maxFee = 20.0m;                           // 20 ლარი მაქსიმალური საფასური
        const decimal nightServiceFee = 3.0m;                   // 3 ლარი ღამის მომსახურების საფასური 
        const decimal nightThresholdMinutes = 720.0m;           
        
Console.WriteLine("Enter transport type \n1-Car\n2-Motorcycle\n3-Bus\n4-Truck");
int TransportType = int.TryParse(Console.ReadLine()!, out int parsedTransportType) ? parsedTransportType : 0;
if (TransportType < 1 || TransportType > 4)
{
    while (true)
    {
        Console.WriteLine("Invalid transport type. Please enter a number between 1 and 4.");
        TransportType = int.TryParse(Console.ReadLine()!, out int transportType) ? transportType : 0;
        if (TransportType >= 1 && TransportType <= 4)
        {
            break;
        }
    }
}
Console.WriteLine("Enter day of the week 1-7 \n1 = Monday\n2 = Tuesday \n3 = Wednesday\n4 = Thursday\n5 = Friday\n6 = Saturday \n7 = Sunday");
int DayOfWeek = int.TryParse(Console.ReadLine()!, out int parsedDayOfWeek) ? parsedDayOfWeek : 0;
if (DayOfWeek < 1 || DayOfWeek > 7)
{
    while (true)
    {
        Console.WriteLine("Invalid day of the week. Please enter a number between 1 and 7.");
        DayOfWeek = int.TryParse(Console.ReadLine()!, out int dayOfWeek) ? dayOfWeek : 0;
        if (DayOfWeek >= 1 && DayOfWeek <= 7)
        {
            break;
        }
    }
}
Console.WriteLine("Enter parking time (1-1440 minutes):");
int parkingTime;
while (!int.TryParse(Console.ReadLine(), out parkingTime) || parkingTime < 1 || parkingTime > 1440)
{
    Console.WriteLine("Invalid parking time. Please enter a whole number between 1 and 1440.");
}
Console.WriteLine("Is the customer a regular customer? (1-Yes, 0-No):");
int IsRegularCustomer = int.TryParse(Console.ReadLine()!, out int parsedIsRegularCustomer) ? parsedIsRegularCustomer : 0;
if (IsRegularCustomer != 0 && IsRegularCustomer != 1)
{
    while (true)
    {
        Console.WriteLine("Invalid input for regular customer. Please enter 1 for Yes or 0 for No.");
        IsRegularCustomer = int.TryParse(Console.ReadLine()!, out int isRegularCustomer) ? isRegularCustomer : 0;
        if (IsRegularCustomer == 0 || IsRegularCustomer == 1)
        {
            break;
        }
    }
}
Console.WriteLine("Is the vehicle electric? (1-Yes, 0-No):");
int IsElectricVehicle = int.TryParse(Console.ReadLine()!, out int parsedIsElectricVehicle) ? parsedIsElectricVehicle : 0;
if (IsElectricVehicle != 0 && IsElectricVehicle != 1)
{
    while (true)
    {
        Console.WriteLine("Invalid input for electric vehicle. Please enter 1 for Yes or 0 for No.");
        IsElectricVehicle = int.TryParse(Console.ReadLine()!, out int isElectricVehicle) ? isElectricVehicle : 0;
        if (IsElectricVehicle == 0 || IsElectricVehicle == 1)
        {
            break;
        }
    }
}

 int chargedHours = parkingTime / 60;
        if (parkingTime % 60 != 0)
        {
        chargedHours++;
        }
        discount = 0.0m;
    if (DayOfWeek == 6 || DayOfWeek == 7)
        {
        discount += saturdaySundayDiscount;
        discount = Math.Min(discount, maxDiscount); 
        }
    if(IsRegularCustomer == 1)
        {
        discount += regularCustomerDiscount;
        discount = Math.Min(discount, maxDiscount); 
        }
    if (IsElectricVehicle == 1 && TransportType is 1 or 2)
    {
    discount += electricVehicleDiscount;
    discount = Math.Min(discount, maxDiscount); 
    }
       
                  
    decimal rate = TransportType switch
    {
        1 => carRate,
        2 => motorcycleRate,
        3 => busRate,
        4 => truckRate,
        _ => throw new ArgumentOutOfRangeException(nameof(TransportType), "Invalid transport type.")
    };
    decimal parkingFee = 0m;
        if (parkingTime > freeParkingTime)
        {
            decimal fee = rate * chargedHours;
            if (parkingTime > nightThresholdMinutes)
                fee += nightServiceFee;

            parkingFee = fee * (1m - discount);
            parkingFee = Math.Min(parkingFee, maxFee);
        }
                string transportName = TransportType switch
        {
            1 => "Car",
            2 => "Motorcycle",
            3 => "Bus",
            4 => "Truck",
            _ => throw new ArgumentOutOfRangeException(nameof(TransportType), "Invalid transport type.")
        };

        Console.WriteLine($"Vehicle Type = {transportName}");
        Console.WriteLine($"Weekday (1-7) = {DayOfWeek}");
        Console.WriteLine($"Parking Duration (minutes) = {parkingTime}");
        Console.WriteLine($"Regular Customer (1-Yes, 0-No) = {IsRegularCustomer}");
        Console.WriteLine($"Electric Vehicle = {IsElectricVehicle}");
        Console.WriteLine($"Parking fee for {transportName} = {parkingFee:F2}₾");
}
}       
