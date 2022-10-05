# Microservice

![110304529-c5b70180-800c-11eb-832b-a2751b5bda76](https://user-images.githubusercontent.com/104774843/186057165-515aa636-95d4-446f-b036-ecf07b9a8e8c.png)

MicroServices -->

1.Catalog microservice

    ASP.NET Core Web API application
    REST API principles, CRUD operations
    MongoDB NoSQL database connection on docker containerization
    N-Layer implementation with Repository Pattern
    Swagger Open API implementation
    Dockerfile and docker-compose implementation

2.Basket microservice 


    ASP.NET Core Web API application
    REST API principles, CRUD operations
    Redis database connection on docker containerization
    Consume Discount Grpc Service for inter-service sync communication to calculate product final price
    Publish BasketCheckout Queue with using MassTransit and RabbitMQ
    Swagger Open API implementation
    Dockerfile and docker-compose implementation

3.Discount microservice


    ASP.NET Grpc Server application
    Build a Highly Performant inter-service gRPC Communication with Basket Microservice
    Exposing Grpc Services with creating Protobuf messages
    Using Dapper for micro-orm implementation to simplify data access and ensure high performance
    PostgreSQL database connection and containerization
    Dockerfile and docker-compose implementation
    
    
4.Ordering microservice


    ASP.NET Core Web API application
    Implementing DDD, CQRS and Clean Architecture with using Best Practices
    Developing CQRS with using MediatR, FluentValidation and AutoMapper nuget packages
    Consuming RabbitMQ BasketCheckout event queue with using MassTransit-RabbitMQ Configuration
    SqlServer database connection and containerization
    Using Entity Framework Core ORM and auto migrate to SqlServer when application Startup
    Swagger Open API implementation
    Dockerfile and docker-compose implementation
    
    
    
    
For messaging I used - 

    rabbit MQ, Masstransit
    
For email trigger I used  - 
    
    SENDGRID by Twillio
    
 
To Run -
    
    
    1. Clone it and start docker. (.NET 5 required)
    2. Run "docker-compose -f docker-compose.yml -f docker-compose.override.yml up –d" command
