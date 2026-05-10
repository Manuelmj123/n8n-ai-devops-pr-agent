# PayDesk + n8n + Azure DevOps Agent Workflow

This project is a simple but real demo I built so I could test an agentic development workflow using **n8n** and **Azure DevOps**.

The idea was simple:

I wanted a clean project living in Azure DevOps that an automation workflow could pull down, modify, prepare files for, and eventually open a pull request against.

That is where **PayDesk** comes in.

PayDesk is a mini POS demo website built with ASP.NET Core MVC. It is small enough to understand quickly, but real enough to test useful automation against.

---

## What PayDesk Is

PayDesk is a clean mini point-of-sale demo app.

It includes:

- A modern dashboard
- A checkout page
- Product catalog
- Add to cart
- Update quantity
- Remove item
- Clear cart
- Apply discount code
- Complete sale
- Generate receipt
- Smooth UI animations
- Session-backed cart state

The app is intentionally simple, but the architecture is still clean and thought out.

---

## PayDesk Tech Stack

PayDesk uses:

```text
ASP.NET Core MVC
C#
Razor Views
Custom CSS
Vanilla JavaScript
ASP.NET Core Session
In-memory product catalog
Dependency Injection
```

This is not a React app right now. It is a traditional ASP.NET Core MVC app with Razor views and a modern custom UI.

---

## Architecture Patterns Used

The goal was not just to make the app look nice. I wanted the code to have enough architecture to explain in an article and to make the project feel like a real software demo.

The main patterns used are:

```text
Strategy: Discounts
Factory: Receipts
State: Session-backed cart
Singleton: In-memory product catalog
```

---

## Strategy Pattern: Discounts

The Strategy Pattern is used for the discount system.

Instead of putting a bunch of discount `if` statements inside the checkout controller, each discount rule can live in its own class.

Example:

```text
PAYDESK10
```

That discount is handled by its own strategy class.

The pricing service does not need to know every discount rule. It asks the discount factory which strategy should be used, then applies it.

This keeps the pricing logic clean and makes it easy to add more discounts later.

Important files:

```text
Services/Discounts/IDiscountStrategy.cs
Services/Discounts/TenPercentDiscountStrategy.cs
Services/Discounts/NoDiscountStrategy.cs
Services/Discounts/DiscountStrategyFactory.cs
Services/Pricing/PricingService.cs
```

---

## Factory Pattern: Receipts

The Factory Pattern is used for receipt creation.

When a sale is completed, PayDesk needs to create a receipt with:

- Receipt number
- Created date
- Cart items
- Pricing summary
- Subtotal
- Discount
- Tax
- Total

Instead of building the receipt manually inside the controller, the app delegates that responsibility to the `ReceiptFactory`.

That keeps the controller cleaner and gives receipt creation one dedicated place.

Important files:

```text
Services/Receipts/IReceiptFactory.cs
Services/Receipts/ReceiptFactory.cs
Models/Receipt.cs
Controllers/CheckoutController.cs
```

---

## State: Session-Backed Cart

The cart uses ASP.NET Core Session.

This is not the full classic State Pattern where an object changes behavior based on its internal state, but it is state management inside the app architecture.

The user can:

- Add items
- Update quantities
- Remove items
- Clear the cart
- Complete a sale

The cart service stores the current cart in session using the key:

```text
PayDesk.Cart
```

This lets the cart survive between page requests without needing a database for the first demo version.

Important files:

```text
Services/Cart/ICartService.cs
Services/Cart/SessionCartService.cs
Extensions/SessionExtensions.cs
Program.cs
Controllers/CheckoutController.cs
```

---

## Singleton: In-Memory Product Catalog

The product catalog is registered as a Singleton.

For this demo, the products are stored in memory and do not change per request. Because of that, ASP.NET Core can create one shared `InMemoryProductCatalog` instance and reuse it anywhere `IProductCatalog` is needed.

This is wired up in `Program.cs`:

```csharp
builder.Services.AddSingleton<IProductCatalog, InMemoryProductCatalog>();
```

The dashboard uses this catalog for product stats.

The checkout page uses it to display products and find products by ID when adding them to the cart.

Important files:

```text
Services/Products/IProductCatalog.cs
Services/Products/InMemoryProductCatalog.cs
Program.cs
```

---

## Why I Built PayDesk

I usually publish my repos to GitHub or Bitbucket, but for this workflow I needed a project inside Azure DevOps.

So I created PayDesk as a clean demo repo.

The goal was not to build a massive app. The goal was to build something simple enough to move fast, but real enough to test the automation properly.

PayDesk gave me a project I could:

- Push to Azure DevOps
- Pull down inside a workflow
- Modify with an agent
- Prepare generated files
- Push changes back
- Create a pull request

---

## n8n Setup

For the automation side, I used n8n.

I ran n8n locally using the open-source Docker image.

Example `docker-compose.yml`:

```yaml
services:
  n8n:
    image: n8nio/n8n:2.19.2
    container_name: n8n-local
    ports:
      - "5678:5678"
    env_file:
      - .env
    environment:
      - N8N_RESTRICT_FILE_ACCESS_TO=/workspace
      - N8N_BLOCK_FILE_ACCESS_TO_N8N_FILES=false
      - NODE_FUNCTION_ALLOW_BUILTIN=fs,path
    volumes:
      - n8n_data:/home/node/.n8n
      - C:/Users/manue/Desktop/n8n-local/n8n-workspace:/workspace
    restart: unless-stopped

volumes:
  n8n_data:
```

Then I started it with:

```bash
docker compose up --build --no-cache
```

After that, n8n runs locally at:

```text
http://localhost:5678
```

---

## Why the Workspace Volume Matters

This part matters:

```yaml
- C:/Users/manue/Desktop/n8n-local/n8n-workspace:/workspace
```

That mounts a local folder into the n8n container.

The workflow can safely read and write files inside `/workspace`.

I also restricted n8n file access with:

```text
N8N_RESTRICT_FILE_ACCESS_TO=/workspace
```

That way, the automation does not have access to the whole machine.

It only has access to the workspace folder.

Cleaner, safer, and way less scary.

---

## High-Level Workflow

The workflow idea looks like this:

```text
n8n starts the workflow
↓
Connects to Azure DevOps
↓
Pulls or prepares repo information
↓
Runs the agent workflow
↓
Generates or modifies files
↓
Writes files into the workspace
↓
Pushes changes to Azure DevOps
↓
Creates a pull request
```

The goal is to keep the agent workflow outside the app.

That means if I want to change the automation later, I can update the n8n workflow instead of changing the PayDesk application itself.

---

## Why n8n Made Sense Here

The first version of this idea used GitHub Actions and an agent directly inside the website.

It worked, but it felt too coupled to the application.

With n8n, the workflow can live outside the app.

That makes it easier to:

- Change the automation visually
- Add new steps
- Swap APIs
- Connect to Azure DevOps
- Control file preparation
- Keep the app cleaner

That was the main reason I wanted to try it.

---

## Running PayDesk Locally

Open the PayDesk solution in Visual Studio and run the app.

Or from the terminal, run:

```bash
dotnet run
```

Then open the local URL shown in the terminal.

Main pages:

```text
/              Dashboard
/Checkout      Checkout page
```

Use this discount code during checkout:

```text
PAYDESK10
```

---

## Medium Article Screenshot Ideas

Good screenshots to include:

```text
1. PayDesk dashboard UI
2. PayDesk checkout UI
3. Azure DevOps repo page
4. n8n running locally
5. n8n workflow canvas
6. Program.cs dependency injection setup
7. Discount Strategy files
8. PricingService using the strategy
9. SessionCartService
10. ReceiptFactory
11. InMemoryProductCatalog singleton registration
```

---

## Main Lesson

The main lesson from this project is simple:

You do not always need to bake agent workflows directly into your application.

Sometimes it is cleaner to let the app stay focused on being the app, and let a workflow tool like n8n handle the automation around it.

PayDesk was the demo project.

n8n was the workflow engine.

Azure DevOps was the repo target.

And the whole point was to see if I could connect them into one clean agentic workflow.

Turns out, it works.
