## Users Microservice
	The Users Microservice is part of the eCommerce platform and is responsible for user-related operations.
	It is built using ASP.NET Core and follows a layered architecture to separate API handling, business logic, and data access.

## Technology Stack

	1.ASP.NET Core Web API
	2.PostgreSQL
	3.Dapper
    4.AutoMapper
	5.FluentValidation
	6.Swagger / OpenAPI

<img src="./docs/images/UserService.png" alt="Clean Architecture" width="500" />


## Clean Architecture

<img src="./docs/images/clean_architecture.png" alt="Clean Architecture" width="500" />


## User Models

<img src="./docs/images/usermodels.png" alt="User Service Models" width="500" />

## Users Repository

<img src="./docs/images/UsersRepository.png" alt="User Repository" width="500" />

## Users Service

<img src="./docs/images/userServices.png" alt="User Services" width="500" />

## Users Controller

<img src="./docs/images/usercontroller.png" alt="User Controller" width="500" />

## Auto Mapper

	AutoMapper is used to map between API DTOs and application/domain models, reducing repetitive property-mapping code. 
	Mapping profiles define the mapping rules used by the Users Service.

### NuGet Packages of AutoMapper

#### AutoMapper

	This package is the core AutoMapper library that provides the fundamental functionality for object-to-object mapping.
	It includes the "Mapper" class (using which you can perform object mappings), configuration mechanisms and the core mapping logic.

#### AutoMapper.Extensions.Microsoft.DependencyInjection

	This package is an extension to the core "AutoMapper" package.
	It provides extension methods allows us to add auto mapper profiles as services into the IoC container.

## PostgreSQL

	PostgreSQL is an open-source relational database that also supports semi-structured data through JSON and JSONB.

	1. Cost-effective (no licensing cost)
	2. Cross-platform (supports Linux hosting also)

### PostgreSQL NuGet Packages

#### Npgsql

		This package is the Managed Data Provider for PostgreSQL, allowing .NET applications to connect and interact with PostgreSQL databases.

		Npgsql stands for ".NET PostgreSQL".

		It supports both "Entity Framework Core" and "Dapper".


<img src="./docs/images/entity.png" alt="User Service Models" width="400" />


### Dapper

	Dapper is a lightweight micro-ORM that provides direct control over SQL queries and can reduce ORM overhead in certain workloads. 
	Performance depends on the query, data access pattern, and application requirements.
	
	1. Dapper supports parameterized SQL queries, which help prevent SQL injection when used correctly.
	2. Provides grip on raw SQL queries.
	3. Allows you to map query results to strongly-typed objects.

### NuGet Packages of Dapper

#### Dapper

	This package encapsulates the Dapper framework's essential components and functionalities, 
	which allows the developers to execute SQL scripts against databases such as SQL Server, MySQL or PostgreSQL etc.

### Dapper Methods

#### 1. QueryAsync<T>

	Executes a SQL query (SELECT statement) and maps the results to a strongly-typed list of objects.
	
	IEnumerable<MyClass> result = await connection.QueryAsync<MyClass>("SELECT * FROM TableName");

#### 2. QueryFirstOrDefaultAsync<T>

	Executes a SQL query (SELECT statement), reads the first row of the result set and maps the results to a strongly-typed list of objects.
	It returns the default value (null) if no rows selected.

	MyClass? result = await connection.QueryFirstOrDefaultAsync<MyClass>("SELECT * FROM TableName WHERE Condition");

#### 3. ExecuteAsync<T>

	Executes a SQL command (INSERT, UPDATE or DELETE statements) and returns the number of affected rows.
	
	int rowsCount = await connection.ExecuteAsync("INSERT INTO TableName(Column1, Column2) VALUES(@Property1, @Property2)", modelObject);

	int rowsCount = await connection.ExecuteAsync("UPDATE TableName SET Column1 = @Property1 WHERE Condition", modelObject);

	int rowsCount = await connection.ExecuteAsync("DELETE FROM TableName WHERE Condition");


### Fluent Validation
	
	FluentValidation is a popular .NET library that provides a fluent mechanism for defining model validations.

#### Data Annotations

	public class ModelClass
	{
		[Required(ErrorMessage = "Required Error Message")]
		[StringLength(maxValue, MinimumLength = minValue, ErrorMessage = "Length Error Message")]
		public type Property1 { get; set; }
	}

#### Fluent Validation

	public class Validator : AbstractValidator<ModelClass>
	{
		public PersonValidator()
		{
			RuleFor(model => model.Property1)
			.NotEmpty().WithMessage("Required Error Message")
			.Length(minValue, maxValue).WithMessage("Length Error Message");
		}
	}


### Swagger
	
	Swagger is a set of open-source tools that help developers to generate interactive UI to document, test RESTful services.
	Swagger is a set of tools to implement Open API.

#### 1. Swasbuckle.AspNetCore

	(Framework that makes it easy to use swagger in asp.net core)

#### 2. Swagger

	(Set of tools to generate UI to document & test RESTful services)

#### 3. Open API

	(Specification that defines how to write API specifications in JSON)