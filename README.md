Setup:

1) docker compose up -d --build seq database
Login: admin
Password: adminpass
You need to create an API key and add it to both appsetting files.

2) Apply the migrations with the "dotnet ef database update" command.

3) Once complete, docker compose up -d --build
The app will initially add the necessary data to the database using the seed logic.
You will be able to access the website and API.
http://localhost:5245 — for the Blazor website
http://localhost:5192/swagger — for testing the Swagger API.
