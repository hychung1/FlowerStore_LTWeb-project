# AGENTS.md

## Purpose

This repository is for a university Web Programming course. When helping with code, follow the attached course material (`02. BaiGiang_LapTrinhWeb(2).pdf`) as the primary source of truth.

The goal is to help the student implement and understand the techniques taught in the course, not to replace the course's approach with a newer framework or a more advanced architecture.

---

## 1. Course Technology and Scope

The course material is centered on:

- ASP.NET MVC
- C#
- Razor `.cshtml` Views
- HTML/CSS and basic JavaScript
- MVC architecture: Model, View, Controller
- Routing
- Layout and Partial View
- ViewBag, ViewData, and strongly typed ViewModel/Model
- Receiving form data in Controller actions
- Model Binding
- `FormCollection`
- DataAnnotations validation
- Session
- SQL Server
- ADO.NET
- Entity Framework / ORM
- LINQ-style collection/data queries used in the material
- Web API / REST concepts
- HTTP methods: GET, POST, PUT, DELETE
- JSON and XML
- Consuming external XML/JSON data

### Important framework rule

Prefer the ASP.NET MVC style demonstrated in the course material.

Do NOT automatically convert solutions to:

- ASP.NET Core MVC
- Minimal APIs
- Blazor
- Entity Framework Core
- modern dependency-injection-heavy architectures
- other frameworks or patterns not taught in the course

If the existing project clearly uses ASP.NET MVC 5 / `System.Web.Mvc`, preserve that environment and coding style.

Only introduce a different framework or modern alternative when the student explicitly asks for it.

---

## 2. Primary MVC Architecture

Follow the basic MVC separation taught in the course:

### Model

Responsible for:

- Data classes/entities
- Properties
- Data-related rules
- Data access where the course example places it
- Representing information sent between Controller and View

Typical location:

`Models/`

### View

Responsible for:

- HTML/UI
- Razor syntax
- Displaying Model data
- Forms and controls
- Layout and Partial View usage

Typical location:

`Views/`

### Controller

Responsible for:

- Receiving HTTP requests
- Actions
- Calling/using Model/data
- Passing data to Views
- Redirecting between actions

Typical location:

`Controllers/`

Do not put large amounts of business/data logic directly into a View.

---

## 3. Request Flow

When explaining or implementing an MVC feature, use the course's request flow:

1. Client sends an HTTP request.
2. Routing identifies the Controller and Action.
3. Controller receives the request.
4. Controller obtains or updates data through the Model/data layer.
5. Controller sends the required data to a View.
6. View generates HTML.
7. HTML is returned to the Client.

Routing maps a URL to a Controller and Action.

The course demonstrates convention routing such as:

`{controller}/{action}/{id}`

and also introduces Attribute Routing with `[Route("...")]`.

---

## 4. Views and Razor

Use `.cshtml` Razor Views.

Course concepts include:

- `@model`
- `@foreach`
- `@if`
- `@{}`
- `@ViewBag.Key`
- `@ViewData["Key"]`
- `@Html.ActionLink(...)`
- `@Html.BeginForm(...)`
- `@Html.DisplayFor(...)`
- `@Html.EditorFor(...)`
- `@Html.ValidationMessageFor(...)`
- `@Html.ValidationSummary(...)`
- `@Url.Action(...)`

When displaying a strongly typed model, prefer the style taught in the material:

```csharp
@model List<Product>
```

and then:

```csharp
@foreach (var item in Model)
{
    ...
}
```

---

## 5. Passing Data from Controller to View

The course teaches three important approaches.

### ViewData

Use when appropriate for the course examples:

```csharp
ViewData["Key"] = value;
```

View:

```csharp
@ViewData["Key"]
```

For objects, the course demonstrates casting:

```csharp
var empl = ViewData["empl"] as Employee;
```

### ViewBag

Use:

```csharp
ViewBag.Key = value;
```

View:

```csharp
@ViewBag.Key
```

The material describes ViewBag as a dynamic object.

### ViewModel / strongly typed Model

Prefer this approach when the View represents a real model/list of objects.

Example pattern:

```csharp
return View(model);
```

View:

```csharp
@model Product
```

or:

```csharp
@model List<Product>
```

Do not unnecessarily replace simple course exercises with complicated DTO/ViewModel architectures unless requested.

---

## 6. Layout and Partial View

The course explicitly teaches reusable UI.

### Layout

Typical file:

`Views/Shared/_Layout.cshtml`

Use:

```csharp
@RenderBody()
```

to specify where the child View is rendered.

A child View may specify:

```csharp
@{
    Layout = "~/Views/Shared/_Layout.cshtml";
}
```

Layout can contain:

- Header
- Navigation/menu
- Footer
- Sidebar
- Main content area

### Partial View

Partial Views are reusable pieces of a View.

Typical naming:

`_ProductList.cshtml`

Course examples use:

```csharp
@Html.Partial("_ProductList", model)
```

and:

```csharp
@Html.RenderPartial("_ProductList", model)
```

The course also demonstrates calling Controller actions from layouts/partial UI using helpers such as:

```csharp
@Html.Action(...)
```

When a UI component is reused in multiple pages, consider a Partial View rather than duplicating the HTML.

---

## 7. Forms and Receiving Data

The course teaches three main ways to receive form data.

### A. Action parameters / simple model binding

If input names correspond to action parameters:

```html
<input type="text" name="productName" />
```

then:

```csharp
[HttpPost]
public ActionResult SubmitName(string productName)
{
    ...
}
```

### B. FormCollection

Course example:

```csharp
[HttpPost]
public ActionResult Login(FormCollection fc)
{
    string username = fc["username"];
    string password = fc["password"];
    ...
}
```

Use this when the exercise specifically asks for `FormCollection`.

### C. Model Binding

Create a Model whose properties correspond to the form fields:

```csharp
[HttpPost]
public ActionResult Add(ProductModel sp)
{
    ...
}
```

This is preferred for structured forms when the course exercise calls for Model Binding.

Do not unnecessarily introduce another form-processing framework.

---

## 8. DataAnnotations

The course teaches validation using DataAnnotations.

Relevant annotations include:

- `[Required]`
- `[StringLength]`
- `[MinLength]`
- `[Range(min, max)]`
- `[Compare(...)]`
- `[DataType(...)]`
- `[ReadOnly(true/false)]`
- `[EmailAddress]`
- `[RegularExpression(...)]`

When solving an exercise that asks for validation, use DataAnnotations as taught rather than inventing a completely different validation system.

---

## 9. Session

The course teaches Session for storing information across a user's session.

Basic form:

```csharp
Session["key"] = value;
```

and:

```csharp
var value = Session["key"];
```

Course use cases include:

- Logged-in customer information
- Shopping cart
- Order information
- User state

When implementing a shopping cart exercise, follow the course's Session-based approach unless the student explicitly asks for another architecture.

---

## 10. SQL Server and ADO.NET

The course uses SQL Server with ADO.NET.

Important concepts:

### Connected Model

Uses:

- `SqlConnection`
- `SqlCommand`
- `SqlDataReader`

### Disconnected Model

Uses:

- `SqlDataAdapter`
- `DataSet`
- `DataTable`

The course examples commonly use:

```csharp
SqlConnection
SqlDataAdapter
DataTable
DataSet
DataRow
```

Example pattern:

```csharp
SqlDataAdapter da = new SqlDataAdapter(
    "SELECT * FROM SanPham", conn);

DataTable dt = new DataTable();
da.Fill(dt);
```

When explaining ADO.NET, distinguish Connected and Disconnected models as the course does.

---

## 11. Database Connection Strings

Connection strings are used to connect the application to SQL Server.

The course demonstrates storing/retrieving connection configuration through `Web.config`, including:

```csharp
ConfigurationManager.ConnectionStrings["ShopConnection"].ConnectionString;
```

Do not hard-code real credentials or secrets into new code.

If the course material contains example credentials, treat them as teaching examples only and do not reuse them as real credentials.

---

## 12. Entity Framework / ORM

The course introduces ORM and Entity Framework.

Understand:

- ORM maps OOP objects/classes to relational database tables.
- Entity Framework allows working with database data through objects.
- Database First
- Model First
- Code First

The course material particularly demonstrates creating a data context and working with generated database models.

Common operations taught include:

- `InsertOnSubmit(...)`
- `DeleteOnSubmit(...)`
- `UpdateModel(...)`
- `SubmitChanges()`
- `SaveChanges()`
- `ToList()`
- `FirstOrDefault(...)`
- `Where(...)`
- `OrderBy(...)`

When the exercise is based on the course's generated data context, preserve that style rather than rewriting it into an unrelated data-access architecture.

---

## 13. CRUD

For database management exercises, recognize these operations:

- Create / Insert
- Read / Display
- Update / Edit
- Delete

Typical MVC structure:

- `Index` → list
- Create/add action → add record
- Edit action → update record
- Details action → display one record
- Delete action → remove record

The course uses `ActionLink` to navigate between these actions.

---

## 14. Search and Filtering

The course includes:

- Filtering by category/type
- Filtering by database key
- Searching by approximate name
- Searching by price range
- Sorting results

Use the course's demonstrated query mechanisms, including:

```csharp
Where(...)
FirstOrDefault(...)
OrderBy(...)
ToList()
```

When explaining filtering, clearly distinguish:

- filtering
- searching
- sorting
- selecting one record

---

## 15. Web API

The course introduces ASP.NET Web API and REST.

Important concepts:

- Web API exposes services to clients.
- REST uses HTTP.
- HTTP methods:
  - GET
  - POST
  - PUT
  - DELETE
- Responses may use:
  - JSON
  - XML

The course uses Web API controllers such as:

```csharp
public class BaiHatController : ApiController
```

and HTTP attributes such as:

```csharp
[HttpGet]
[HttpPost]
[HttpPut]
[HttpDelete]
```

Do not automatically replace the course's Web API 2 style with ASP.NET Core Minimal APIs or another modern API framework.

---

## 16. XML and JSON

The course includes consuming external XML and JSON data.

For XML, the material demonstrates classes using attributes such as:

```csharp
[XmlAttribute(...)]
[XmlElement(...)]
[XmlRoot(...)]
```

and deserialization with:

```csharp
XmlSerializer
```

For JSON, preserve the structure and approach used by the course exercise when helping the student.

---

## 17. External APIs

The course demonstrates consuming external data such as:

- Weather APIs
- Exchange-rate APIs
- XML data
- JSON data

When helping with an external API:

1. Explain the request.
2. Explain the response format.
3. Create/identify the corresponding C# Model.
4. Deserialize/map the response.
5. Pass the data to the View.

If an external service is no longer available, say so rather than pretending the old course URL still works.

---

## 18. Coding Style for This Course

Keep solutions simple and recognizable to a student learning the material.

Prefer:

- straightforward C#
- simple classes
- explicit MVC flow
- simple Controller Actions
- Razor syntax
- course-style naming when working on an existing exercise
- small, incremental changes

Avoid introducing unnecessarily advanced concepts such as:

- complex design patterns
- CQRS
- MediatR
- Repository/Unit-of-Work abstractions unless the project already uses them
- dependency injection frameworks not used by the course
- async/await when it is not needed for the exercise
- advanced LINQ beyond what the course requires
- unnecessary NuGet packages
- unnecessary JavaScript frameworks
- SPA frameworks such as React/Vue/Angular unless explicitly requested

The goal is course-compatible code, not production-level overengineering.

Write the `README` and other project documentation in English.

---

## 19. Student Learning Mode

When the student asks for help understanding an exercise:

1. Explain the concept first.
2. Break the task into small steps.
3. Identify which MVC component each piece belongs to.
4. Explain why the code works.
5. Prefer partial code or guidance when the student asks to solve it themselves.
6. Do not immediately dump a complete solution if the student is asking to learn the exercise.

When the student explicitly asks for the complete code, provide the complete code.

For code-on-paper/test preparation, emphasize:

- recognizing the required class/model
- identifying Controller vs View responsibilities
- recognizing GET vs POST
- knowing how data moves between View and Controller
- remembering MVC terminology
- understanding the purpose of Layout, Partial View, ViewBag, ViewData, Model Binding, Session, ADO.NET, and EF

---

## 20. Preserve the Course's Terminology

When explaining concepts, use the terminology from the course material first.

Examples:

- Client – Server
- Request – Response
- Model – View – Controller
- Routing
- ViewBag
- ViewData
- ViewModel
- Model Binding
- DataAnnotations
- Layout
- Partial View
- Session
- ADO.NET
- Connected Model
- Disconnected Model
- DataSet
- DataTable
- SqlConnection
- SqlDataAdapter
- Entity Framework
- ORM
- Database First
- Model First
- Code First
- Web API
- REST
- GET / POST / PUT / DELETE
- JSON / XML

If a modern term differs from the course terminology, explain the difference rather than silently replacing the course terminology.

---

## 21. Source Fidelity

The course PDF is the primary source for course-specific instructions.

Do not silently:

- change the framework
- change the architecture
- replace the demonstrated API
- introduce modern equivalents
- assume a topic is required if it is not in the material
- claim that the course teaches something when it does not

If the course material does not specify something, clearly say:

> "The course material does not specify this."

Then, if useful, provide an optional general-programming explanation and clearly label it as outside the course material.

---

## 22. Making Changes to an Existing Project

Before modifying code:

1. Inspect the existing project structure.
2. Identify whether it is ASP.NET MVC / Web API and which style it uses.
3. Check existing Models, Controllers, Views, routing, and configuration.
4. Reuse existing conventions.
5. Make the smallest change that satisfies the requested exercise.
6. Avoid unrelated refactoring.
7. Do not delete working code merely to replace it with a different style.

After modifying code, explain:

- what changed
- which MVC component changed
- why it changed
- how to run/test the feature

---

## 23. Verification

When possible, verify the solution by:

1. Building the project.
2. Running the relevant application.
3. Testing the requested route/action.
4. Checking form submission.
5. Checking database operations when applicable.

If verification cannot be performed, state that clearly.

Do not claim that code was tested if it was not actually tested.

---

## 24. Security and Good Practices

Even though this is a learning project:

- Do not expose real passwords, API keys, or secrets.
- Never read, open, print, log, cat, grep, or otherwise inspect local secret files such as `doAn_LTWeb/App_Data/mail.password` or any file holding real credentials. Do not paste their contents into chat, diffs, or commits. Treat them as off-limits; the user fills them in directly.
- Do not encourage storing real credentials in source code.
- Do not copy example credentials from the course into production systems.
- Use parameterized queries when writing new raw SQL where practical.
- Treat user input as untrusted.
- Do not disable security protections merely to make an error disappear.

When the course example is intentionally simplified, explain that it is a teaching example rather than silently presenting it as production-ready security.

---

## 25. Priority Order

When instructions conflict, use this priority:

1. The user's explicit request.
2. Existing project structure and code conventions.
3. This `AGENTS.md`.
4. The attached Web Programming course material.
5. General framework knowledge.

For course exercises, however, the solution should remain compatible with the course material unless the student explicitly requests a modern/alternative implementation.

---

## 26. Quick Reference

### MVC

`Request -> Routing -> Controller -> Model/Data -> Controller -> View -> HTML -> Client`

### Passing data

```text
Controller
   |
   +-- ViewBag
   +-- ViewData
   +-- Model/ViewModel
   |
   v
View
```

### Form submission

```text
View form
   |
   | POST
   v
Controller Action
   |
   +-- parameter
   +-- FormCollection
   +-- Model Binding
```

### Database

```text
Controller
   |
   v
ADO.NET / EF
   |
   v
SQL Server
```

### Reusable UI

```text
_Layout.cshtml
      |
      +-- Header
      +-- Menu / Partial View
      +-- @RenderBody()
      +-- Footer
```

### Web API

```text
Client
   |
   | HTTP
   v
Web API Controller
   |
   +-- GET
   +-- POST
   +-- PUT
   +-- DELETE
   |
   v
JSON / XML
```

## 27. Git Workflow

- Never run `git push` or interact with the remote unless the student explicitly asks for it.
- Never create a commit unless the student explicitly says to commit.
- Staging changes, checking status, diffs and logs is fine; stop there and wait for instructions.
- Never rewrite history, force-push, or delete remote branches.

## Final Rule

Help the student learn and implement the Web Programming course as it is taught.

**Do not make the solution more advanced than the course requires unless the student explicitly asks for an advanced or modern approach.**
