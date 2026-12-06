
#!/bin/bash

cd "$(dirname "$0")" || exit 1

RESULTS="bin/Debug/net10.0/allure-results"
REPORT="bin/Debug/net10.0/allure-report"

# Clean previous execution results
rm -rf "$RESULTS"

# Execute tests
dotnet test
TEST_EXIT_CODE=$?

# Generate standalone HTML report
if [ -d "$RESULTS" ]; then
    allure generate "$RESULTS" \
        --clean \
        --single-file \
        -o "$REPORT" || exit 1

    echo "Allure HTML report generated successfully."

    # Automatically open the report on macOS
    open "$REPORT/index.html"
else
    echo "Allure results not found."
    exit 1
fi

exit "$TEST_EXIT_CODE"
