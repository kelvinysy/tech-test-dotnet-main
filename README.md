### Planning

- Move most of the validation logic out of MakePayment
- The code looks so nested in all the switch case if statements, get rid of nesting as best you can
- surely we don't need to do result.Success = false every time, can consolidate a bunch of this
- Account checking can be consolidated and accountDataStore type selection can be moved out
- Flag checking can be consolidated
- Personally don't like the namespace adding indentation to everything

### What I did

- Added Program because it didn't exist
- Added appsettings file as the code seems to indicate that one should exist
- Added DataStoreOptions class and DataStoreType Enum
- Changed PaymentService to load DataStoreOptions through DI
- Added IDataStore interface and used it
- Changed paymentService to use the IDataStore
- Make IDataStore get picked up through DI on program start
- Wrote tests, used ai to help but ended up rewriting almost every test to fit what I want to do
- I tried something fancy by using KeyedSingleton but I think NUnit doesn't seem to support mocking it properly so I went with a Factory
- got stuck for a bit trying to get tests to run properly
- moved flag checking outside of switch statement
- combined account null and flag checking into one if statement
- flipped logic so success is false by default, shorter code
- I think it might be a little overkill if this is the full logic, but I moved the payment validation out of the function into separate validators, also easier to test
- made tests simpler
- Not sure if the test where I inlineAutoData'ed all the cases is the best way to go about it. Autodata doesn't seem to do the combinations when looking in debug mode
- did some formatting to make code look a little nicer (goodbye indentations)

Assumptions Made: Validators and DataStores only need to be created once, at startup. If they need to be dynamically updated at runtime, implementation needs to change to pick up changes on every use. 

I spent over 3 hours on this, but a big portion of it was figuring out IDE and nuget package issues. I haven't used rider on this machine in a while and I think something was messed up. I also haven't set up a new project in a while and don't remember which packages I usually use (Microsoft.Extensions.Hosting, AutoFixture.NUnit4). I used ai to write out tests quickly but ended up refactoring the tests so much I could have saved some time writing them myself anyways.

If I had more time, and probably out of scope, I would have liked to manually test the PaymentService, like smoke testing. Probably would have required a snapshot test and some code to call MakePayment outside of the tests. 