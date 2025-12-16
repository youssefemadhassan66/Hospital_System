using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using HIS_V3.Services.Interfaces;
using HIS_V3.Data.DTOs;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System;

namespace HIS_V3.Controllers.Admin
{
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private readonly ISpecializationService _specializationService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            ISpecializationService specializationService, 
            ILogger<AdminController> logger)
        {
            _specializationService = specializationService;
            _logger = logger;
        }

     
       
        
    }
}