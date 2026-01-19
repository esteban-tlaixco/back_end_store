using Microsoft.AspNetCore.Server.IIS.Core;
using store_net.Data;
using store_net.Entities;
using store_net.Entities.dtos;
using System.Collections.Generic;
using System.Linq;

namespace store_net.Business
{
    public class ArticuloService : IArticuloService
    {
        private readonly IArticuloDao articuloDao;

        public ArticuloService(IArticuloDao articuloDao)
        {
            this.articuloDao = articuloDao;
        }

        public List<Articulo> all()
        {
            return articuloDao.all();
        }

        public List<ArticuloVentaDto> articulosVenta(int id)
        {
            return articuloDao.articulosVenta(id);
        }

        public int delete(string codigo)
        {
            //antes de eliminar articulo se elimina la relacion tabla tienda
            try
            {
                int eliminado = articuloDao.delete_articulo_tienda(codigo);
                if (eliminado > 0) {
                    return articuloDao.delete(codigo);
                }
                return 0;
            }
            catch (System.Exception)
            {

                return 0;
            }
            
        }

        public Articulo findById(string codigo)
        {
            return articuloDao.findById(codigo).FirstOrDefault();
        }

        public int save(ArticuloRequest request)
        {
            int responsearticulo = 0;
            try
            {
                responsearticulo = articuloDao.save(new Articulo()
                {
                    codigo = request.codigo,
                    descripcion = request.descripcion,
                    precio = request.precio,
                    imagen = request.imagen,
                    stock = request.stock,
                });

                if (responsearticulo > 0) { 
                    Articulo articulo = articuloDao.findByCodigo(request.codigo).FirstOrDefault();
                    if (articulo != null) {
                        try
                        {
                            return articuloDao.save_articulo_tienda(articulo.codigo, request.id_tienda);
                        }
                        catch (System.Exception ex)
                        {

                            return 0;
                        }
                    }
                }
                //Si falla algo retorna bandera de no guardado correctamente
                return 0;

            }
            catch (System.Exception e)
            {

                return 0;
            }
             
        }

        public int update(Articulo request)
        {
            return articuloDao.update(request);
        }
    }
}
