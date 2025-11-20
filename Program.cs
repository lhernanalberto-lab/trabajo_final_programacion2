using System;

namespace RestauranteApp
{
   
    
    public class Nodo<T>
    {
        public T Value;
        public Nodo<T> Next;
        public Nodo(T value) { Value = value; Next = null; }
    }

    public class ListaEnlazada<T>
    {
        private Nodo<T> head;
        public int Count { get; private set; }

        public ListaEnlazada() { head = null; Count = 0; }

        public void AddLast(T value)
        {
            var node = new Nodo<T>(value);
            if (head == null) { head = node; }
            else
            {
                var curr = head;
                while (curr.Next != null) curr = curr.Next;
                curr.Next = node;
            }
            Count++;
        }

        public bool Remove(Predicate<T> match)
        {
            Nodo<T> prev = null;
            var curr = head;
            while (curr != null)
            {
                if (match(curr.Value))
                {
                    if (prev == null) head = curr.Next;
                    else prev.Next = curr.Next;
                    Count--;
                    return true;
                }
                prev = curr;
                curr = curr.Next;
            }
            return false;
        }

        public T Find(Predicate<T> match)
        {
            var curr = head;
            while (curr != null)
            {
                if (match(curr.Value)) return curr.Value;
                curr = curr.Next;
            }
            return default(T);
        }

        public void ForEach(Action<T> action)
        {
            var curr = head;
            while (curr != null)
            {
                action(curr.Value);
                curr = curr.Next;
            }
        }
    }

    public class Cola<T>
    {
        private Nodo<T> head;
        private Nodo<T> tail;
        public int Count { get; private set; }
        public Cola() { head = tail = null; Count = 0; }
        public void Enqueue(T value)
        {
            var node = new Nodo<T>(value);
            if (tail == null) head = tail = node; else { tail.Next = node; tail = node; }
            Count++;
        }
        public T Dequeue()
        {
            if (head == null) throw new InvalidOperationException("Cola vacía");
            var v = head.Value;
            head = head.Next;
            if (head == null) tail = null;
            Count--;
            return v;
        }
        public T Peek() { if (head == null) throw new InvalidOperationException("Cola vacía"); return head.Value; }
    }

    public class Pila<T>
    {
        private Nodo<T> head;
        public int Count { get; private set; }
        public Pila() { head = null; Count = 0; }
        public void Push(T value) { var node = new Nodo<T>(value); node.Next = head; head = node; Count++; }
        public T Pop() { if (head == null) throw new InvalidOperationException("Pila vacía"); var v = head.Value; head = head.Next; Count--; return v; }
        public T Peek() { if (head == null) throw new InvalidOperationException("Pila vacía"); return head.Value; }
    }

    
    public class Cliente
    {
        public string Cedula { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public override string ToString() => $"{Cedula} - {NombreCompleto} ({Celular})";
    }

    public class Plato
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }

        public override string ToString() => $"[{Codigo}] {Nombre} - {Precio:C2}";
    }

    public class PlatoPedido
    {
        public string CodigoPlato { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal => Cantidad * PrecioUnitario;
    }

    public enum EstadoPedido { PENDIENTE, DESPACHADO }

    public class Pedido
    {
        private static long contador = 1;
        public string IdPedido { get; }
        public string CedulaCliente { get; set; }
        public ListaEnlazada<PlatoPedido> Platos { get; } = new ListaEnlazada<PlatoPedido>();
        public decimal Total { get; set; }
        public DateTime FechaHora { get; set; }
        public EstadoPedido Estado { get; set; }

        public Pedido()
        {
            IdPedido = (contador++).ToString("D6");
            FechaHora = DateTime.Now;
            Estado = EstadoPedido.PENDIENTE;
        }

        public override string ToString() => $"{IdPedido} | Cliente: {CedulaCliente} | {FechaHora} | {Estado} | Total: {Total:C2}";
    }

    public class Restaurante
    {
        public string ID { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Dueno { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;

       
        public ListaEnlazada<Cliente> Clientes { get; } = new ListaEnlazada<Cliente>();
        public ListaEnlazada<Plato> Menu { get; } = new ListaEnlazada<Plato>();
        public Cola<Pedido> PedidosPendientes { get; } = new Cola<Pedido>();
        public Pila<PlatoPedido> HistorialPlatosServidos { get; } = new Pila<PlatoPedido>();

        public decimal GananciasDia { get; set; }

        public override string ToString() => $"{ID} - {Nombre} (Dueño: {Dueno})";
    }

   
    public class SistemaRestaurante
    {
        private ListaEnlazada<Restaurante> restaurantes = new ListaEnlazada<Restaurante>();

        public void Iniciar()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA RESTAURANTE ===");
                Console.WriteLine("1. Administrar restaurantes");
                Console.WriteLine("2. Salir");
                Console.Write("Opción: ");
                var op = Console.ReadLine();
                switch (op)
                {
                    case "1": MenuRestaurantes(); break;
                    case "2": salir = true; break;
                }
            }
        }

        private void MenuRestaurantes()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("--- Restaurantes ---");
                Console.WriteLine("1. Crear restaurante");
                Console.WriteLine("2. Listar restaurantes");
                Console.WriteLine("3. Seleccionar restaurante (por ID)");
                Console.WriteLine("4. Volver");
                Console.Write("Opción: ");
                var op = Console.ReadLine();
                switch (op)
                {
                    case "1": CrearRestaurante(); break;
                    case "2": ListarRestaurantes(); break;
                    case "3": SeleccionarRestaurante(); break;
                    case "4": back = true; break;
                }
            }
        }

        private void CrearRestaurante()
        {
            var r = new Restaurante();
            Console.Write("ID: "); r.ID = Console.ReadLine();
            Console.Write("Nombre: "); r.Nombre = Console.ReadLine();
            Console.Write("Dueño: "); r.Dueno = Console.ReadLine();
            Console.Write("Celular: "); r.Celular = Console.ReadLine();
            Console.Write("Dirección: "); r.Direccion = Console.ReadLine();
            restaurantes.AddLast(r);
            Console.WriteLine("Restaurante creado. Presione Enter..."); Console.ReadLine();
        }

        private void ListarRestaurantes()
        {
            Console.WriteLine("Lista de restaurantes:");
            restaurantes.ForEach(r => Console.WriteLine(r.ToString()));
            Console.WriteLine("Presione Enter..."); Console.ReadLine();
        }

        private void SeleccionarRestaurante()
        {
            Console.Write("Ingrese ID: "); var id = Console.ReadLine();
            var r = restaurantes.Find(x => x.ID == id);
            if (r == null) { Console.WriteLine("No encontrado."); Console.ReadLine(); return; }
            MenuRestaurante(r);
        }

        private void MenuRestaurante(Restaurante r)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine($"--- {r.Nombre} ---");
                Console.WriteLine("1. Clientes");
                Console.WriteLine("2. Platos (menú)");
                Console.WriteLine("3. Tomar pedido");
                Console.WriteLine("4. Despachar pedido");
                Console.WriteLine("5. Reportes");
                Console.WriteLine("6. Volver");
                Console.Write("Opción: "); var op = Console.ReadLine();
                switch (op)
                {
                    case "1": MenuClientes(r); break;
                    case "2": MenuPlatos(r); break;
                    case "3": TomarPedido(r); break;
                    case "4": DespacharPedido(r); break;
                    case "5": MostrarReportes(r); break;
                    case "6": back = true; break;
                }
            }
        }

        private void MenuClientes(Restaurante r)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear(); Console.WriteLine("--- Clientes ---");
                Console.WriteLine("1. Crear cliente"); Console.WriteLine("2. Listar clientes"); Console.WriteLine("3. Eliminar cliente"); Console.WriteLine("4. Volver");
                Console.Write("Opción: "); var op = Console.ReadLine();
                switch (op)
                {
                    case "1": CrearCliente(r); break;
                    case "2": ListarClientes(r); break;
                    case "3": EliminarCliente(r); break;
                    case "4": back = true; break;
                }
            }
        }

        private void CrearCliente(Restaurante r)
        {
            var c = new Cliente();
            Console.Write("Cédula: "); c.Cedula = Console.ReadLine();
            Console.Write("Nombre completo: "); c.NombreCompleto = Console.ReadLine();
            Console.Write("Celular: "); c.Celular = Console.ReadLine();
            Console.Write("Email: "); c.Email = Console.ReadLine();
            r.Clientes.AddLast(c);
            Console.WriteLine("Cliente agregado. Enter..."); Console.ReadLine();
        }

        private void ListarClientes(Restaurante r)
        {
            Console.WriteLine("Clientes:");
            r.Clientes.ForEach(c => Console.WriteLine(c.ToString()));
            Console.WriteLine("Enter..."); Console.ReadLine();
        }

        private void EliminarCliente(Restaurante r)
        {
            Console.Write("Cédula a eliminar: "); var id = Console.ReadLine();
            bool ok = r.Clientes.Remove(c => c.Cedula == id);
            Console.WriteLine(ok ? "Eliminado." : "No encontrado."); Console.ReadLine();
        }

        private void MenuPlatos(Restaurante r)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear(); Console.WriteLine("--- Platos (Menú) ---");
                Console.WriteLine("1. Agregar plato"); Console.WriteLine("2. Listar platos"); Console.WriteLine("3. Eliminar plato"); Console.WriteLine("4. Volver");
                Console.Write("Opción: "); var op = Console.ReadLine();
                switch (op)
                {
                    case "1": AgregarPlato(r); break;
                    case "2": ListarPlatos(r); break;
                    case "3": EliminarPlato(r); break;
                    case "4": back = true; break;
                }
            }
        }

        private void AgregarPlato(Restaurante r)
        {
            var p = new Plato();
            Console.Write("Código: "); p.Codigo = Console.ReadLine()??""; 
            Console.Write("Nombre: "); p.Nombre = Console.ReadLine()??"";
            Console.Write("Descripción: "); p.Descripcion = Console.ReadLine()??"";
            Console.Write("Precio: "); p.Precio = decimal.Parse(Console.ReadLine());
            r.Menu.AddLast(p);
            Console.WriteLine("Plato agregado. Enter..."); Console.ReadLine();
        }

        private void ListarPlatos(Restaurante r)
        {
            Console.WriteLine("Menú:"); r.Menu.ForEach(p => Console.WriteLine(p.ToString())); Console.WriteLine("Enter..."); Console.ReadLine();
        }

        private void EliminarPlato(Restaurante r)
        {
            Console.Write("Código a eliminar: "); var cod = Console.ReadLine();
            bool ok = r.Menu.Remove(p => p.Codigo == cod);
            Console.WriteLine(ok ? "Eliminado." : "No encontrado."); Console.ReadLine();
        }

        private void TomarPedido(Restaurante r)
        {
            Console.Write("Cédula del cliente: "); var ced = Console.ReadLine();
            var cliente = r.Clientes.Find(c => c.Cedula == ced);
            if (cliente == null) { Console.WriteLine("Cliente no registrado."); Console.ReadLine(); return; }

            var pedido = new Pedido { CedulaCliente = ced };
            bool adding = true;
            while (adding)
            {
                Console.WriteLine("Seleccione código del plato (o FIN para terminar):");
                r.Menu.ForEach(p => Console.WriteLine(p.ToString()));
                Console.Write("Código: "); var cod = Console.ReadLine();
                if (cod.ToUpper() == "FIN") break;
                var plato = r.Menu.Find(pl => pl.Codigo == cod);
                if (plato == null) { Console.WriteLine("Código no encontrado."); continue; }
                Console.Write("Cantidad: "); int cant = int.Parse(Console.ReadLine());
                var pp = new PlatoPedido { CodigoPlato = plato.Codigo, Cantidad = cant, PrecioUnitario = plato.Precio };
                pedido.Platos.AddLast(pp);
                pedido.Total += pp.Subtotal;
                Console.WriteLine("Agregado al pedido.");
            }

            Console.WriteLine($"Total pedido: {pedido.Total:C2}. Confirmar? (S/N)");
            var conf = Console.ReadLine();
            if (conf.ToUpper() == "S") { r.PedidosPendientes.Enqueue(pedido); Console.WriteLine("Pedido encolado."); }
            else Console.WriteLine("Pedido cancelado.");
            Console.ReadLine();
        }

        private void DespacharPedido(Restaurante r)
        {
            if (r.PedidosPendientes.Count == 0) { Console.WriteLine("No hay pedidos pendientes."); Console.ReadLine(); return; }
            var p = r.PedidosPendientes.Dequeue();
            p.Estado = EstadoPedido.DESPACHADO;
            r.GananciasDia += p.Total;
            // Añadir platos al historial
            p.Platos.ForEach(pp => r.HistorialPlatosServidos.Push(pp));
            Console.WriteLine($"Despachado: {p}"); Console.ReadLine();
        }

        private void MostrarReportes(Restaurante r)
        {
            Console.WriteLine($"Ganancias del día: {r.GananciasDia:C2}");
            Console.WriteLine("Platos servidos (últimos):");
            try
            {
                int n = Math.Min(10, r.HistorialPlatosServidos.Count);
                for (int i = 0; i < n; i++) Console.WriteLine(r.HistorialPlatosServidos.Pop().CodigoPlato);
            }
            catch { }
            Console.WriteLine("Enter..."); Console.ReadLine();
        }
    }

  
    public class Program
    {
        public static void Main(string[] args)
        {
            var sistema = new SistemaRestaurante();
            sistema.Iniciar();
        }
    }
}

