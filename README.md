# JSON Request Generator - ASP.NET MVC

## Overview

This project was a pre-prototype developed in ASP.NET MVC to automate the generation of specifically formatted JSON requests for QA testing. The project was inspired in part by [Todd Birchard's article](https://hackersandslackers.com/extract-data-from-complex-json-python/) and served as an opportunity to deepen my understanding of C#, .NET, and JSON serialization/deserialization.

Though the project was eventually abandoned in favor of a more streamlined solution using Postman JavaScript, it remains a valuable demonstration of my C# and .NET skills.

## Problem Statement

During QA, mock JSON requests need to be created or modified to accommodate various test cases. Each request must:

- Have a unique order ID
- Include a group of products with matching quantity values, few to many thousand
- Use serial numbers that are unique and iterated correctly
- Ensure date values are dynamically updated while preserving the format

Manually modifying these JSON requests was inefficient, especially when dealing with large datasets. This project aimed to automate the process, reducing effort and minimizing errors.

## Features

- **JSON Input Handling:** Accepts JSON input via file upload or direct paste.
- **Dynamic JSON Parsing:** Recursively searches and identifies nested properties within JSON structures.
- **Automated Iteration:** Generates unique serial numbers, order IDs, and dates based on predefined patterns.
- **Output Options:** Displays modified JSON on the webpage and provides the option to save it as a file.

## Key Learnings

- **ASP.NET MVC:** Implemented the Model-View-Controller pattern effectively.
- **JSON Handling in C#:** Explored `System.Text.Json` for parsing and manipulating deeply nested JSON data.
- **Recursive Parsing:** Developed an algorithm to traverse arbitrary JSON structures and locate specific properties dynamically.
- **Code Simplicity Matters:** The project originally attempted to handle overly complex JSON scenarios when simpler solutions sufficed for real-world use cases.

## Future Enhancements (If Continued)

While this project is no longer being actively developed, potential improvements could include:

- **Theming Support:** A toggle for light/dark mode and a corporate-style UI.
- **Enhanced UI/UX:** More intuitive interface for selecting JSON properties to modify.
- **Integration with External APIs:** Support for fetching and validating sample JSON data from APIs.

## Installation & Usage

1. Clone the repository:

   ```sh
   git clone https://gitlab.com/your-username/json-request-generator.git

   ```

2. Open the project in Visual Studio.
3. Build and run the solution.
4. Use the web interface to upload or paste a JSON file, configure modifications, and generate output.

## Why Showcase This Project?

Even though this project was eventually replaced, it showcases my practical experience in:

- ASP.NET MVC framework
- C# JSON serialization/deserialization
- Dynamic object iteration and modification
- Designing a structured solution to an automation problem
