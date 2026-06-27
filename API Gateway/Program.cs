using Ocelot.DependencyInjection; //brings ocelot features like dependecnyinjection lets you register ocelot services into the app
using Ocelot.Middleware;  //lets you add ocleot into request pipeline so it can handle request
 
var builder = WebApplication.CreateBuilder(args); //builder setup things like configuration,logging,dependency injection

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true); //tells the app tp read settings from ocelot.json and file contains routing rules(which incoming request go to which backend service) , optionalm:false=the file must exist, reloadOnChnage:true= if you edit the file while the app is running ,it reloads automatically
//register ocelot services
builder.Services.AddOcelot(); //add ocelot into app service container without this ocleot would not be avaialble when the app runs

var app = builder.Build(); //app is ready to add middleware and run

//use ocelot midleware 
await app.UseOcelot(); //adds ocelot to request pipeline it makes you app acts as an API gateway
//when a request comes in, ocelot checks ocelot.json and forwars the request to the corrected backend service

app.Run();
