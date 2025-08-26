@echo off
echo Running Discount Code Server Test Client...
echo.
echo This will test the server functionality by:
echo 1. Generating some discount codes
echo 2. Testing code usage (will fail since we don't know the actual codes)
echo.
echo Make sure the server is running first!
echo.
pause

dotnet run test
