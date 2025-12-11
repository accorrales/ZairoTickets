using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.DTOs.Support;

public record StatusCountDto(string Estado, int Cantidad);
public record MonthCountDto(int Year, int Month, int Cantidad);
public record TechKpiDto(string Nombre, int Abiertos, int Resueltos, double SlaResolucionOkPct);

public record AdminDashboardDto(
    List<StatusCountDto> PorEstado,
    List<MonthCountDto> CreadosPorMes,
    double PromedioValoraciones,
    double SlaRespOkPct,
    double SlaResOkPct,
    List<TechKpiDto> RankingTecnicos,
    List<StatusCountDto> CategoriasConMasIncumplimientos
);