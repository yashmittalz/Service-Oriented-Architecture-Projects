# Distributed Software Development & Service-Oriented Architecture Portfolio

This repository contains a collection of projects demonstrating core concepts in Distributed Computing, Service-Oriented Computing (SOC), and Service-Oriented Architecture (SOA). The projects range from basic web service creation to complex multithreading simulations and data serialization.

## 🛠️ Technology Stack
* **Languages:** C#
* **Frameworks/Environments:** .NET Framework, ASP.NET Web Forms, ASP.NET Web API, WCF (Windows Communication Foundation)
* **Data Formats & Protocols:** XML, XSD, JSON, SOAP, REST, HTTP
* **Tools:** Visual Studio, GitHub Pages, Newtonsoft.Json

---

## 📁 Project Breakdown

### Project 1: Browser and Basic Web Services
**Objective:** Understand the separation of concerns between Service Providers and Application Builders by creating and consuming remote web services.
* **Method & Implementation:** 
  * Developed foundational WCF services (e.g., Temperature Conversion, String Sorting).
  * Implemented an ASP.NET Web Application (and Windows Forms App) acting as a custom web browser to consume these services.
  * Integrated elective features such as a functional calculator, text encryption/decryption, and live stock quote retrieval.
* **What I Learned:** How to define service contracts, generate service proxies, and bind client applications to remote SOAP endpoints.

### Project 2: Multithreading & Event-Driven Simulation
**Objective:** Master thread lifecycle management, synchronization, and event-driven programming in a distributed environment.
* **Method & Implementation:** 
  * Built a C# Console Application simulating a stock/hotel block purchasing system featuring multiple "Agent" (Client) threads and "Company" (Server) threads.
  * Implemented a `MultiCellBuffer` to facilitate communication between threads.
  * Utilized **Semaphores** to manage buffer availability and **Monitors/Locks** to prevent race conditions during read/write operations.
  * Engineered a custom Pricing Model that emitted `PriceCut` events via C# Delegates, triggering asynchronous order processing.
* **What I Learned:** Handling producer-consumer problems, preventing deadlocks, managing thread safety, and implementing publish-subscribe event architectures.

### Project 3: Service-Oriented Architecture & "TryIt" Integration
**Objective:** Design a 4-tier Service-Oriented Architecture (Presentation, Application Logic, Service, and Data Management layers) and deploy a directory of functional APIs.
* **Method & Implementation:** 
  * Developed a mix of **WSDL (SOAP)** and **RESTful** services using ASP.NET Web API 2 and ASMX.
  * Created a front-end "TryIt" page acting as a service directory, allowing users to input parameters and test the services directly via the GUI.
  * Implemented specific data-processing services, such as a `WordFilter` (Regex-based HTML/stop-word removal) and `WordCount` (dictionary-based frequency counting returning serialized JSON).
* **What I Learned:** The structural differences between SOAP and REST paradigms, HTTP request routing, and how to effectively compose a presentation layer that seamlessly integrates disparate APIs.

### Project 4: XML Data Structuring & Serialization
**Objective:** Master data validation, structuring, and transformation using XML and JSON technologies.
* **Method & Implementation:** 
  * Designed a complex XML schema (`.xsd`) and a corresponding valid XML dataset representing a directory of National Parks.
  * Intentionally mutated the XML to create error test cases (e.g., missing tags, invalid roots, missing attributes).
  * Wrote a C# validation engine using `XmlReader` and `XmlReaderSettings` to programmatically validate the XML against the XSD and trap schema violations.
  * Serialized valid XML data into structured JSON using `Newtonsoft.Json`.
  * Hosted the raw XML and XSD files publicly using GitHub Pages for remote retrieval.
* **What I Learned:** Strict schema enforcement, programmatic error trapping in document parsing, and cross-format data serialization.