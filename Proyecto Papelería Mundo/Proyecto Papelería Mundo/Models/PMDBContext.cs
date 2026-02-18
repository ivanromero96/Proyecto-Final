using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
namespace Proyecto_Papelería_Mundo.Models
{
    public class PMDBContext : DbContext
    {
        public PMDBContext(DbContextOptions<PMDBContext> options) : base(options)
        {

        }

        public virtual DbSet<productos> producto { get; set; }
        public virtual DbSet<clientes> cliente { get; set; }
        public virtual DbSet<rol_usuario> Rol_s { get; set; }
        public virtual DbSet<usuario> usuariod { get; set; }
        public virtual DbSet<ListaCompra> ListaDBC { get; set; }
		public virtual DbSet<Registro_Venta> Registro_VentaDBC {  get; set; }
		public virtual DbSet<Tipo_Pago> Tipo_PagoDBC { get; set; }
		public virtual DbSet<detalle_registro_venta> Detalle_RegistroDBC {  get; set; }



		protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<productos>(tv =>
            {
                tv.HasKey(col => col.id);
                tv.Property(col => col.id).UseIdentityColumn().ValueGeneratedOnAdd();

                tv.Property(col => col.referencia).HasMaxLength(256);
                tv.Property(col => col.nombre).HasMaxLength(256);
                tv.Property(col => col.cantidad_disponible).HasMaxLength(256);
                tv.Property(col => col.precio).HasMaxLength(256);
                tv.Property(col => col.activo).HasColumnName("activo").HasDefaultValue("true");// mod300126
                tv.ToTable("productos");
                tv.HasQueryFilter(c => c.activo);//mod300126

            });
			modelBuilder.Entity<clientes>(tv =>
			{
				tv.HasKey(col => col.id_clientes);
				tv.Property(col => col.id_clientes).UseIdentityColumn().ValueGeneratedOnAdd();

				tv.Property(col => col.número_documento).HasMaxLength(256);
				tv.Property(col => col.nombres).HasMaxLength(256);
				tv.Property(col => col.apellidos).HasMaxLength(256);
				tv.Property(col => col.teléfono).HasMaxLength(256);
				tv.Property(col => col.dirección).HasMaxLength(256);
				tv.Property(col => col.correo).HasMaxLength(256);
				tv.Property(col => col.activo).HasColumnName("activo").HasDefaultValue("true");// mod
				tv.ToTable("clientes");
                tv.HasQueryFilter(c => c.activo);//mod
            });

            modelBuilder.Entity<rol_usuario>(tv =>
			{
				tv.HasKey(col => col.id_rol);
				tv.Property(col => col.id_rol).UseIdentityColumn().ValueGeneratedOnAdd();

				tv.Property(col => col.Nombre_rol).HasMaxLength(256);
				
				tv.ToTable("rol_usuario");

			});
			modelBuilder.Entity<usuario>(tv =>
			{
				tv.HasKey(col => col.id_usuario);
				tv.Property(col => col.id_usuario).UseIdentityColumn().ValueGeneratedOnAdd();

				tv.Property(col => col.número_documento).HasMaxLength(50);
				tv.Property(col => col.nombres).HasMaxLength(50);
				tv.Property(col => col.apellidos).HasMaxLength(50);
				tv.Property(col => col.teléfono).HasMaxLength(50);
				tv.Property(col => col.dirección).HasMaxLength(50);
				tv.Property(col => col.correo).HasMaxLength(50);
				tv.Property(col => col.contraseña).HasMaxLength(50);
				tv.Property(col => col.rol_id).HasMaxLength(50);
                tv.Property(col => col.activo).HasColumnName("activo").HasDefaultValue("true");// mod210126

                tv.ToTable("usuario");
                tv.HasQueryFilter(c => c.activo);//mod210126

                tv.HasOne(d => d.rol).WithMany(p => p.Usuariosu)  //aqui se establece la relacion
				.HasForeignKey(d => d.rol_id)
				.HasConstraintName("FK__usuario__rol_id__4F7CD00D");
			});

			modelBuilder.Entity<ListaCompra>(tv =>
			{
				tv.HasKey(col => col.id);
				tv.Property(col => col.id).UseIdentityColumn().ValueGeneratedOnAdd();

				tv.Property(col => col.precio).HasMaxLength(50);
				tv.Property(col => col.cantidad_solicitada).HasMaxLength(50);
				tv.Property(col => col.precio_cantidad).HasMaxLength(50);
				tv.Property(col => col.productos_id).HasMaxLength(50);


				tv.ToTable("ListaCompra");

				tv.HasOne(d => d.ProductosLC).WithMany(p => p.LC)  //aqui se establece la relacion
				.HasForeignKey(d => d.productos_id)
				.HasConstraintName("FK__lista_com__produ__5629CD9C");
			});

			modelBuilder.Entity<Registro_Venta>(tv =>

			{
				tv.HasKey(col => col.Id_Registro);
				tv.Property(col => col.Id_Registro).UseIdentityColumn().ValueGeneratedOnAdd();

				tv.Property(col => col.Fecha).HasMaxLength(50);
				tv.Property(col => col.Valor_Venta).HasMaxLength(50);
				tv.Property(col => col.Cliente_Id).HasMaxLength(50);
				tv.Property(col => col.Usuario_Id).HasMaxLength(50);
				tv.Property(col => col.Tipo_Pago_Id).HasMaxLength(50);


				tv.ToTable("Registro_Venta");

				tv.HasOne(d => d.UsuarioRV).WithMany(p => p.Registro_VentaU)  //aqui se establece la relacion
				.HasForeignKey(d => d.Usuario_Id)
				.HasConstraintName("FK__registro___usuar__5CD6CB2B");

				tv.HasOne(d => d.ClientesRV).WithMany(p => p.Registro_VentaC)  //aqui se establece la relacion
				.HasForeignKey(d => d.Cliente_Id)
				.HasConstraintName("FK__registro___clien__5BE2A6F2");

				tv.HasOne(d => d.Tipo_PagoRV).WithMany(p => p.Registro_VentaTP)  //aqui se establece la relacion
				.HasForeignKey(d => d.Tipo_Pago_Id)
				.HasConstraintName("FK__registro___tipo___5DCAEF64");



			});
			modelBuilder.Entity<Tipo_Pago>(tv =>
			{
				tv.HasKey(col => col.Id_Tipo_Pago);
				tv.Property(col => col.Id_Tipo_Pago).UseIdentityColumn().ValueGeneratedOnAdd();

				tv.Property(col => col.Nombre).HasMaxLength(50);

				tv.ToTable("Tipo_Pago");

			});

			modelBuilder.Entity<detalle_registro_venta>(tb => {

				tb.HasKey(col => col.id_detalle);
				tb.Property(col => col.id_detalle).UseIdentityColumn().ValueGeneratedOnAdd();

				tb.Property(col => col.cantidad_vendida).HasMaxLength(50);
				tb.Property(col => col.valor_unidad_dia).HasMaxLength(50);
				tb.Property(col => col.valor_cantidad).HasMaxLength(50);
				tb.Property(col => col.productos_id).HasMaxLength(50);
				tb.Property(col => col.registro_venta_id).HasMaxLength(50);

				tb.ToTable("detalle_registro_venta");

				tb.HasOne(o=>o.Registro_VentaDRV).WithMany(o=>o.DetalleRegistro_VentaRV).
				HasForeignKey(o=>o.registro_venta_id).HasConstraintName("FK_detalle_registro_venta_registro_venta");

                tb.HasOne(o => o.ProductosDRV).WithMany(o => o.DetalleRegistroVentaPro).
                HasForeignKey(o => o.productos_id).HasConstraintName("FK_detalle_registro_venta_productos");
            });
		}


    }
}
