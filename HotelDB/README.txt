ENTITY CORE DOCUMENTATION 

https://learn.microsoft.com/en-us/ef/core/

await https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/await 


When the await operator is applied to the operand that represents an already completed operation, it returns the result of the operation immediately without suspension of the enclosing method. The await operator doesn't block the thread that evaluates the async method. When the await operator suspends the enclosing async method, the control returns to the caller of the method



https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/

No se puede separar el Async del await, entonces estamos diciendo que este codigo va a tener pausas inteligentes, esto quiere decir que vamos a esperar que este proceso termino, por mientras podemos hacer este otro, cuando este completo hacemos un ping para avisar y asi ?

la idea es que la app no quede en idle mientras espera.


drive file https://drive.google.com/drive/folders/1z5UOIg0eFbS71ctWOJbjUr-UoTvkaPpU?usp=drive_link