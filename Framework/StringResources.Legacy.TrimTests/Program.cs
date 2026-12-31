// Run tests
bool success = 
RunTests<CommonTitlesTestsEx>() &&
RunTests<CommonTitlesFormatterTestsEx>() &&
RunTests<MyResourceTests>() &&
RunTests<StringResourceTesterTestsEx>();

WriteLine("Done.");

if (!success) Exit(1);
