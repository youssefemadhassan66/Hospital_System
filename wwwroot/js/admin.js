// wwwroot/js/admin.js
$(document).ready(function() {
    // Handle sidebar navigation
    $('#sidebar .nav-link').on('click', function(e) {
        e.preventDefault();
        
        // Update active state
        $('#sidebar .nav-link').removeClass('active');
        $(this).addClass('active');
        
        var section = $(this).data('section');
        loadSection(section);
    });
    
    // Load section content
    function loadSection(section) {
        // Update title
        var titles = {
            'dashboard': 'Dashboard',
            'specializations': 'Specializations Management',
            'departments': 'Departments Management',
            'staff': 'Staff Management',
            'patients': 'Patient Management',
            'appointments': 'Appointment Management',
            'queue': 'Patient Queue',
            'encounters': 'Clinical Encounters',
            'billing': 'Billing & Invoicing',
            'reports': 'Reports & Analytics',
            'users': 'User Management',
            'roles': 'Role Management',
            'settings': 'System Settings'
        };
        
        $('#sectionTitle').text(titles[section] || 'Dashboard');
        
        // Show loading
        $('#contentArea').html(`
            <div class="text-center py-5">
                <div class="spinner-border text-primary" role="status">
                    <span class="visually-hidden">Loading...</span>
                </div>
                <p class="mt-3">Loading ${titles[section]}...</p>
            </div>
        `);
        
        // Load partial view via AJAX
        $.ajax({
            url: '/Admin/LoadSection',
            type: 'GET',
            data: { section: section },
            success: function(data) {
                $('#contentArea').html(data);
            },
            error: function() {
                $('#contentArea').html(`
                    <div class="alert alert-danger" role="alert">
                        Failed to load content. Please try again.
                    </div>
                `);
            }
        });
    }
    
    // Load dashboard by default
    loadSection('dashboard');
});