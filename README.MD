# Overview

This is an example of a .net web API projet with simple layers as individual projects. I created a new 
WebAPI project using the ASP.NET WebAPI project template, added a few new projects and relocated the code 
from the newly created WebAPI project into those new projects.


## Layer descriptions

The `WebAPI` project contains the just the top level concerns like communication, 
configuration, and the execution environment. It directly references the `Services` project 
and can indirectly reference the `Data` project (for the DI registrations), but should not call any 
functions from the `Data` project. 

The `Services` project is what handles orchestration and servicing of requests and is sometimes 
referred to as the "business logic" layer. It directly references the `Data` project 
and should not directly or indirectly reference the `WebAPI` project. 

The `Data` project is what handles the interation with the different data sources. This is 
usually referred to as the "repository" layer (but "data" is less typing). It should not 
directly or indirectly reference the `WebAPI` and `Services` projects. 

The `Common` project is where functions and entities that would be used across all layers should 
be placed. All projects can reference the `Common` project, but it may not directly or indirectly 
reference any of the other projects.