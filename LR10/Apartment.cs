using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR10
{
    public class Apartment
    {
        public string Address { get; set; }
        public int RoomCount { get; set; }
        public double Area { get; set; }
        public int Floor { get; set; }
        public decimal Price { get; set; }

        public Apartment() { }

        public Apartment(string address, int roomCount, double area, int floor, decimal price)
        {
            Address = address;
            RoomCount = roomCount;
            Area = area;
            Floor = floor;
            Price = price;
        }

        public override string ToString()
        {
            return $"Адрес: {Address}, Комнат: {RoomCount}, Площадь: {Area} м², Этаж: {Floor}, Цена: {Price:C}";
        }
    }
}
