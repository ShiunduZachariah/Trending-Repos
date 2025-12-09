# GitHub Trending CLI

This project is based on the "GitHub Trending CLI" project from [roadmap.sh](https://roadmap.sh/projects/github-trending-cli).

## Project Goal

The main goal of this project is to practice building Command-Line Interface (CLI) applications, integrating with third-party APIs like the GitHub API, and handling configurations, errors, and user input gracefully.

## Project Description

You will create a command-line interface (CLI) tool that interacts with the GitHub API to retrieve and display trending repositories. The tool will allow users to specify a time range (day, week, month, or year) to filter the trending repositories.

The CLI tool will fetch data from the GitHub API and present it in a user-friendly format in the terminal. The tool should be easy to use and provide clear, readable output.

## Core Requirements

- **Language:** You can use any backend language of your choice (e.g., C#, Go, Python, Node.js, Rust).
- **GitHub API:** Utilize the public [GitHub REST API](https://docs.github.com/en/rest) for fetching repository data.
- **Authentication:** No authentication is required for fetching public repository data.

## Features to Implement

- **Time Range Filtering:** Allow users to filter trending repositories by day, week, month, and year.
- **Data Fetching:** Implement logic to fetch data from the GitHub API. This should include proper error handling for network issues or API errors.
- **Data Parsing:** Parse the JSON response from the GitHub API to extract the necessary information.
- **Sorting:** Sort the fetched repositories by their star count in descending order.
- **Output Formatting:** Display the trending repositories in a clear and readable format. Include at least:
    - Repository Name
    - Description
    - Star Count
    - Primary Language

## Command-Line Interface (CLI) Specification

The application should accept the following command-line arguments:

-   `--duration <range>`: Specifies the time range for trending repositories.
    -   Accepted values: `day`, `week`, `month`, `year`.
    -   Default value: `week`.
-   `--limit <number>`: Specifies the maximum number of repositories to display.
    -   Default value: `10`.

### Example Usage

```bash
# Get the top 20 trending repositories for the month
trending-repos --duration month --limit 20

# Get the top 10 trending repositories for the day (default limit)
trending-repos --duration day

# Get the top 10 trending repositories for the week (default duration and limit)
trending-repos
```

## Installation and Setup

This section should guide a developer on how to get the project running on their local machine.

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/your-username/your-repo-name.git
    cd your-repo-name
    ```

2.  **Install dependencies:**
    *(This step depends on the chosen language, e.g., `npm install`, `pip install -r requirements.txt`, `dotnet restore`)*

3.  **Build the project:**
    *(This step also depends on the language, e.g., `npm run build`, `dotnet build`)*

## How to Run and Test

A crucial part of this project is handling various scenarios. Your documentation should explain how to test them.

### Running the Application

Provide instructions on how to run the application from the command line.

-   **Using `dotnet run` (for .NET projects):**
    ```bash
    dotnet run -- --duration day --limit 5
    ```
-   **Running a compiled binary:**
    ```bash
    ./trending-repos --duration day --limit 5
    ```

### Testing Scenarios

You should manually test the following cases to ensure your error handling is robust.

| Scenario                                | Command Example                       | Expected Behavior                                                               |
| --------------------------------------- | ------------------------------------- | ------------------------------------------------------------------------------- |
| **Happy Path**                          | `trending-repos --duration month`     | Displays the top 10 trending repositories for the month.                        |
| **Custom Limit**                        | `trending-repos --limit 20`           | Displays the top 20 trending repositories for the week.                         |
| **Invalid Duration**                    | `trending-repos --duration forever`   | Shows an error message like "Invalid duration. Please use day, week, month, or year." |
| **Invalid Limit (Zero)**                | `trending-repos --limit 0`            | Shows an error message like "Limit must be a positive number."                  |
| **Invalid Limit (Non-numeric)**         | `trending-repos --limit abc`          | Shows an error message for invalid number format.                               |
| **API Error (e.g., no internet)**       | (Disconnect from internet)            | Shows a network error message.                                                  |
| **API Rate Limiting**                   | (Run the command many times quickly)  | Shows a GitHub API rate limit error message.                                    |
