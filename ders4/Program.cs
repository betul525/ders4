 using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ders4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* try-cath (Hata Kontorlü)
               
               try
               {
                  Hata kontrolünün yapılacığı kod bloğu
               }
               catch
               {
                  Hata çıkması durumundsa çalışacak kodlar
               }
               NOT: catch bloğu ihtiyaç hakinde birden fazla kez kullanılabilir.
            */

            try
            {
                Console.WriteLine("Bir sayı giriniz:");
                int sayi = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Girilen Sayı =" + sayi);

            }
            catch (Exception ex) 
            {
                Console.WriteLine("Bir hata oluştu!");
                Console.WriteLine("Hata:" + ex.ToString());
            }

            /*
              DivideByZeroException --> Sıfıra bölme hatası
              IndexOutOfRangeException --> Dizi dışında olma hatası
              FormatException --> veri tipi giriş hatası 
              OverFlowException --> veri tipi değer sınırı aşma hatası
            */


          try
          {
                Console.Write("1. sayı:");
                double sayi1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("2. sayı:");
                double sayi2 = Convert.ToDouble(Console.ReadLine());
                double sonuc = sayi1 / sayi2;
                Console.WriteLine("Sonuç =" + sonuc);

          }
          catch (FormatException)
          {
                Console.WriteLine("Lütfen sayı değerini giriniz!");
          }
          catch (DivideByZeroException)
          {
                Console.WriteLine("Lütfen bölen değeri Sıfır(0) girmeyiniz!");
          }
          catch (OverflowException)
          {
                Console.WriteLine("Sayı değerini çok yüksek !");
          }
          catch (Exception ex)
          {
                Console.WriteLine("Hata:" + ex.Message);
          }
          finally
          {
                Console.WriteLine("Program sona erdi!");
          }

            // Kullanıcıdan doğru veri girişini yapana kadar değer alma
            int sayi3 = 0;
            while(true)
            {
              try
              {
                    Console.WriteLine("Lütfen tam sayı değerini giriniz:");
                    int sayı3 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Girilen değer:" + sayi3);

                    break;

              }
              catch (Exception ex)
              {
                    Console.WriteLine("Hata:" + ex.Message);
              }


                // TryParse() --> hata kontrol sonucunda başarılı ise TRUE , başarısız ise FALSE döndür

                Console.WriteLine("Bir sayı giriniz:");
                string giris = Console.ReadLine();
                int sayi;


                bool sonuc = int.TryParse(giris, out sayi);
                if (sonuc == false)
                {
                    Console.WriteLine("Lütfen sayı giriniz!");
                }
                else
                {
                    Console.WriteLine("Girilen sayı:" + sayi);
                }

                // ürün fiyatını kontrol eden programı yazınız.

                Console.WriteLine("Ürünün fiyatını giriniz:");

                if(double.TryParse(Console.ReadLine(), out double urunFiyat))
                {
                    Console.WriteLine("Girilen sayı:" + urunFiyat);
                }
                else
                {
                    Console.WriteLine("Lütfen ürün fiyatını sayı değeri giriniz!");
                }

                //Doğru sınav notu girilene kadar hata veren uygulama
                
                

               while(true)
               {
                    Console.WriteLine("Lütfen sınav notunu giriniz (0-100:");
                    string notGiris = Console.ReadLine();
                    if (int.TryParse(notGiris, out int notDegeri))
                    {
                        if (notDegeri >= 0 && notDegeri <= 100)
                        {
                            Console.WriteLine("Girilen not değeri:" + notDegeri);
                            break;

                        }
                        else
                        {
                            Console.WriteLine("Lütfen 0-100 arasında bir değer giriniz!");
                        }
                    }

                    else
                    {
                        Console.WriteLine("Lütfen geçerli bir sayı giriniz");
                    }

                }




               






            }
        
                
        
        
        
                
        
        
        
                
        
        }
    }
}
