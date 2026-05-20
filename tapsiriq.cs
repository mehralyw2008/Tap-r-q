using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KassirSatisSistemi
{
    public class Mehsul
    {
        private int Id;
        private string Ad;
        private double Price;
        private int Say;

        public int GetId(){return Id;}
        public string GetAd(){return Ad;}
        public double GetPrice(){return Price;}
        public int GetSay(){return Say;}

        public void SetId(int id){Id=id;}
        public void SetAd(string ad){Ad=ad;}
        public void SetPrice(double price){Price=price;}
        public void SetSay(int say){Say=say;}

        public void StokuAzaltmaq(int say){Say-=say;}

        public void QiymetDeyismek(double newPrice){Price=newPrice;}

        public void Melumat()
        {
            Console.WriteLine(Id+" "+Ad+" "+Price+" "+Say);
        }
    }

    public class SaleItem
    {
        public Mehsul Product;
        public int Say;
        public double Price;

        public double Total(){return Say*Price;}
    }

    public class Sale
    {
        public int Id;
        public DateTime Date=DateTime.Now;
        public List<SaleItem> Items=new List<SaleItem>();

        public double GetTotal()
        {
            double sum=0;
            foreach(var i in Items)sum+=i.Total();
            return sum;
        }

        public void PrintCheck()
        {
            Console.WriteLine("CHEK");
            Console.WriteLine("Tarix:"+Date);
            foreach(SaleItem i in Items)
            {
                Console.WriteLine(i.Product.GetAd()+" x"+i.Say+"="+i.Total());
            }
            Console.WriteLine("TOTAL:"+GetTotal());
        }
    }

    public class DataBase
    {
        private List<Mehsul> products=new List<Mehsul>();
        private List<Sale> sales=new List<Sale>();

        public void AddProduct(Mehsul m){products.Add(m);}

        public void DeleteProduct(int id)
        {
            products.RemoveAll(p=>p.GetId()==id);
        }

        public Mehsul FindById(int id)
        {
            foreach(Mehsul p in products)
            {
                if(p.GetId()==id)return p;
            }
            return null;
        }

        public void AddSale(Sale s){sales.Add(s);}

        public double DailyTotal()
        {
            double sum=0;
            foreach(Sale s in sales)sum+=s.GetTotal();
            return sum;
        }

        public List<Mehsul> GetAll(){return products;}
    }

    class Program
    {
        static void Main()
        {
            DataBase db=new DataBase();

            while(true)
            {
                Console.WriteLine("\n1.Mehsul elave et");
                Console.WriteLine("2.Mehsul sil");
                Console.WriteLine("3.Qiymet deyis");
                Console.WriteLine("4.Satis et");
                Console.WriteLine("5.Mehsullari goster");
                Console.WriteLine("6.Gunluk satis");
                Console.WriteLine("7.Cixis");

                int secim=int.Parse(Console.ReadLine());

                if(secim==1)
                {
                    Mehsul m=new Mehsul();
                    Console.Write("Id:");
                    m.SetId(int.Parse(Console.ReadLine()));
                    Console.Write("Ad:");
                    m.SetAd(Console.ReadLine());
                    Console.Write("Qiymet:");
                    m.SetPrice(double.Parse(Console.ReadLine()));
                    Console.Write("Say:");
                    m.SetSay(int.Parse(Console.ReadLine()));
                    db.AddProduct(m);
                }

                else if(secim==2)
                {
                    Console.Write("Id:");
                    int id=int.Parse(Console.ReadLine());
                    db.DeleteProduct(id);
                }

                else if(secim==3)
                {
                    Console.Write("Id:");
                    int id=int.Parse(Console.ReadLine());
                    Mehsul p=db.FindById(id);
                    if(p!=null)
                    {
                        Console.Write("Yeni qiymet:");
                        p.QiymetDeyismek(double.Parse(Console.ReadLine()));
                    }
                }

                else if(secim==4)
                {
                    Sale sale=new Sale();

                    while(true)
                    {
                        Console.Write("Id(0=bitir):");
                        int id=int.Parse(Console.ReadLine());
                        if(id==0)break;

                        Mehsul p=db.FindById(id);
                        if(p==null){Console.WriteLine("Məhsul tapilmadi");continue;}

                        Console.Write("Say:");
                        int say=int.Parse(Console.ReadLine());

                        if(p.GetSay()<say){Console.WriteLine("Stokda kifayət qədər məhsul yoxdur");continue;}

                        SaleItem item=new SaleItem();
                        item.Product=p;
                        item.Say=say;
                        item.Price=p.GetPrice();

                        sale.Items.Add(item);
                        p.StokuAzaltmaq(say);
                    }

                    double total=sale.GetTotal();
                    Console.WriteLine("Umumi mebleg :"+total);

                    Console.Write("Odenis:");
                    double pay=double.Parse(Console.ReadLine());

                    if(pay<total){Console.WriteLine("Mebleg kifayet etmir");continue;}

                    Console.WriteLine("Qaytarilmali mebleg:"+(pay-total));

                    sale.PrintCheck();
                    db.AddSale(sale);
                }

                else if(secim==5)
                {
                    foreach(Mehsul p in db.GetAll())
                    {
                        p.Melumat();
                    }
                }

                else if(secim==6)
                {
                    Console.WriteLine("Gunluk qazanc:"+db.DailyTotal());
                }

                else if(secim==7)break;
            }
        }
    }
}
