﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

/**
 * This template file is created for ASU CSE445 Distributed SW Dev Assignment 2.
 * Please do not modify or delete any existing class/variable/method names. However, you can add more variables and functions.
 * Uploading this file directly will not pass the autograder's compilation check, resulting in a grade of 0.
 * **/

namespace ConsoleApp1
{
    //delegate declaration for creating events
    public delegate void PriceCutEvent(double stockPrice, Thread agentThread);
    public delegate void OrderProcessEvent(Order order, double orderAmount);
    public delegate void OrderCreationEvent();

    public class MainClass
    {
        public static MultiCellBuffer buffer;
        public static Thread[] investmentAgentThreads;
        public static bool companyThreadRunning = true;
        public static void Main(string[] args)
        {
            
            Console.WriteLine("Inside Main");
            buffer = new MultiCellBuffer();

            Company company = new Company();
            InvestmentAgent investmentAgent = new InvestmentAgent();

            Thread companyThread = new Thread(new ThreadStart(company.StockFun));
            companyThread.Start();

            Company.PriceCut += new PriceCutEvent(investmentAgent.agentOrder);
            Console.WriteLine("Price cut event has been subscribed");
            InvestmentAgent.orderCreation += new OrderCreationEvent(company.takeOrder);
            Console.WriteLine("Order creation event has been subscribed");
            OrderProcessing.OrderProcess += new OrderProcessEvent(investmentAgent.orderProcessConfirm);
            Console.WriteLine("Order process event has been subscribed");

            investmentAgentThreads = new Thread[5];
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Creating  investment agent thread {0}", (i + 1));
                investmentAgentThreads[i] = new Thread(investmentAgent.agentFun);
                investmentAgentThreads[i].Name = (i + 1).ToString();
                investmentAgentThreads[i].Start();
            }
        }
    }

    public class MultiCellBuffer
    {
        // Each cell can contain an order object
        private const int bufferSize = 3; //buffer size
        int usedCells;
        private Order[] multiCells; // ? mark make the type nullable: allow to assign null value
        public static Semaphore getSemaph;
        public static Semaphore setSemaph;

        // extra: per-cell locks to guard reads/writes
        private object[] cellLocks;

        public MultiCellBuffer() //constructor 
        {
            multiCells = new Order[bufferSize];
            // getSemaph starts at 0 (nothing to read yet), max 3
            getSemaph = new Semaphore(0, bufferSize);
            // setSemaph starts at 3 (3 empty spaces to write to), max 3
            setSemaph = new Semaphore(bufferSize, bufferSize);
        }

        public void SetOneCell(Order data)
        {
            setSemaph.WaitOne(); // Wait for an empty cell
            Console.WriteLine("Setting in buffer Cell");
            lock (multiCells) // Lock the buffer to prevent race conditions
            {
                for (int i = 0; i < bufferSize; i++)
                {
                    if (multiCells[i] == null)
                    {
                        multiCells[i] = data;
                        break;
                    }
                }
            }
            Console.WriteLine("Exit Setting in buffer");
            getSemaph.Release(); // Signal that a new item is available to read
        }

        public Order GetOneCell()
        {
            getSemaph.WaitOne(); // Wait for a filled cell
            Order o = null;
            Monitor.Enter(multiCells); // Explicitly required Monitor.Enter by assignment
            try
            {
                for (int i = 0; i < bufferSize; i++)
                {
                    if (multiCells[i] != null)
                    {
                        o = multiCells[i];
                        multiCells[i] = null; // Clear the cell
                        break;
                    }
                }
            }
            finally
            {
                Monitor.Exit(multiCells);
            }
            Console.WriteLine("Exit reading buffer");
            setSemaph.Release(); // Signal that an empty cell is available
            return o;
        }
    }

    public class Order
    {
        //identity of sender of order
        private string senderId;
        //credit card number
        private long cardNo;
        //unit price of stock from company
        private double unitPrice;
        //quantity of stocks to order
        private int quantity;

        //parametrized constructor
        public Order(string senderId, long cardNo, double unitPrice, int quantity)
        {
            this.senderId = senderId;
            this.cardNo = cardNo;
            this.unitPrice = unitPrice;
            this.quantity = quantity;
        }

        //getter methods
        public string getSenderId()
        {
            return senderId;
        }

        public long getCardNo()
        {
            return cardNo;
        }
        public double getUnitPrice()
        {
            return unitPrice;
        }
        public int getQuantity()
        {
            return quantity;
        }
    }

    public class OrderProcessing
    {
        public static event OrderProcessEvent OrderProcess;

        // shared RNG
        private static readonly object randLock = new object();
        private static readonly Random rng = new Random();

        //method to check for valid credit card number input
        public static bool creditCardCheck(long creditCardNumber)
        {
            // Valid if card number is between 5000 and 7000 (per assignment instructions)
            return creditCardNumber >= 5000 && creditCardNumber <= 7000;
        }

        //method to calculate the final charge after adding taxes, location charges, etc
        public static double calculateCharge(double unitPrice, int quantity)
        {
            double baseTotal = unitPrice * quantity;
            
            // Tax between 8% and 12%
            double taxRate = 0;
            // Processing charge between $20 and $80
            double processingCharge = 0;

            lock (randLock)
            {
                taxRate = rng.Next(8, 13) / 100.0;
                processingCharge = rng.Next(20, 81);
            }

            double total = baseTotal + (baseTotal * taxRate) + processingCharge;
            return Math.Round(total, 2); // Round to 2 decimal places for neatness
        }

        //method to process the order
        public static void ProcessOrder(Order order)
        {
            Console.WriteLine("Incoming order from stock with price " + order.getUnitPrice());
            
            if (creditCardCheck(order.getCardNo()))
            {
                double totalAmount = calculateCharge(order.getUnitPrice(), order.getQuantity());
                
                // Emit event back to agent
                if (OrderProcess != null)
                {
                    OrderProcess(order, totalAmount);
                }
            }
        }
    }

    public class InvestmentAgent
    {
        public static event OrderCreationEvent orderCreation;

        // last seen price per agent id (thread name) for order creation
        private static readonly Dictionary<string, double> lastPrice = new Dictionary<string, double>();
        private static readonly object priceLock = new object();

        // RNG
        private static readonly object randLock = new object();
        private static readonly Random rng = new Random();

        public void agentFun()
        {
            Console.WriteLine("Starting investment agent now");
            string myId = Thread.CurrentThread.Name;
            double myLastCheckedPrice = 100; // Starting reference price

            while (MainClass.companyThreadRunning)
            {
                bool shouldBuy = false;
                double currentGlobalPrice;

                lock (priceLock)
                {
                    currentGlobalPrice = lastPrice.ContainsKey("current") ? lastPrice["current"] : 100;
                }

                if (currentGlobalPrice < myLastCheckedPrice)
                {
                    shouldBuy = true;
                    myLastCheckedPrice = currentGlobalPrice;
                }
                else if (currentGlobalPrice > myLastCheckedPrice)
                {
                    myLastCheckedPrice = currentGlobalPrice;
                }

                if (shouldBuy)
                {
                    createOrder(myId);
                    Thread.Sleep(1500); // Sleep so it doesn't spam orders continuously
                }
                Thread.Sleep(200);
            }
        }

        public void orderProcessConfirm(Order order, double orderAmount)
        {
            Console.WriteLine("Investment Agent {0}'s order is confirmed. The amount to be charged is ${1}", order.getSenderId(), orderAmount);
        }

        private void createOrder(string senderId)
        {
            Console.WriteLine("Inside create order");
            long cardNo;
            int qty;
            double currentPrice;

            lock (randLock)
            {
                cardNo = rng.Next(5000, 7001); // Generate valid CC number
                qty = rng.Next(10, 100);       // Buy 10 to 100 shares
            }

            lock (priceLock)
            {
                currentPrice = lastPrice.ContainsKey("current") ? lastPrice["current"] : 100;
            }

            Order newOrder = new Order(senderId, cardNo, currentPrice, qty);
            
            // Send order to company
            MainClass.buffer.SetOneCell(newOrder);

            // Notify company that an order is in the buffer
            if (orderCreation != null)
            {
                orderCreation();
            }
        }

        public void agentOrder(double stockPrice, Thread companyThread) // Callback from company thread
        {
            lock (priceLock)
            {
                lastPrice["current"] = stockPrice;
            }
        }
    }

    public class Company
    {
        static double currentStockPrice = 100; //random current agent price
        static int threadNo = 0;
        static int eventCount = 0;
        public static event PriceCutEvent PriceCut;

        public void StockFun()
        {
            while (eventCount < 10)
            {
                Thread.Sleep(500); // Sleep to allow agents to process
                double p = pricingModel();
                updatePrice(p);
            }
            MainClass.companyThreadRunning = false; // Terminate agent loops when done
        }
        
        //using random method to generate random stock prices
        public double pricingModel()
        {
            Random rnd = new Random();
            double price = rnd.Next(80, 161);
            return price;
        }

        public void updatePrice(double newStockPrice)
        {
            Console.WriteLine("New price is " + newStockPrice);
            if (newStockPrice < currentStockPrice)
            {
                Console.WriteLine("Updating the price and calling price cut event");
                currentStockPrice = newStockPrice;
                eventCount++; // Increment the counter
                
                // Emit the event if there are subscribers
                if (PriceCut != null)
                {
                    PriceCut(newStockPrice, Thread.CurrentThread);
                }
            }
            else
            {
                currentStockPrice = newStockPrice;
            }
        }

        public void takeOrder() // callback from investment agent
        {
            // Read from the buffer
            Order newOrder = MainClass.buffer.GetOneCell();
            if (newOrder != null)
            {
                // Start a new thread from OrderProcessing to process this specific order
                Thread processThread = new Thread(() => OrderProcessing.ProcessOrder(newOrder));
                processThread.Start();
            }
        }
    }
}
