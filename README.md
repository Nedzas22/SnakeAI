# Snake AI

Snake žaidimas su dirbtinio intelekto algoritmais, sukurtas naudojant **Blazor WebAssembly (.NET 10)**.

## Paleidimas

```bash
dotnet run --project SnakeAI
```

Naršyklėje atidaryti `https://localhost:5001`

## Žaidimo režimai

- **Žaisti pačiam** — valdymas rodyklių mygtukais
- **AI režimas** — gyvatę valdo pasirinktas algoritmas

## Algoritmai

| Algoritmas | Kaip veikia |
|---|---|
| **A\*** | `f(n) = g(n) + h(n)` — optimalus, randa trumpiausią kelią |
| **Greedy Best-First** | Naudoja tik `h(n)` — greitesnis, bet ne visada optimalus |
| **BFS** | Plotinis ieškojimas — garantuoja trumpiausią kelią, be euristikos |
| **Hill Climbing** | 1 žingsnio lookahead — greičiausias, dažnai įstringa |

Visi algoritmai, neradę kelio iki maisto, pereina į **Survival mode** (flood-fill).

## Technologijos

- Blazor WebAssembly (.NET 10)
- C# — jokio JavaScript
- SVG žaidimo lenta
