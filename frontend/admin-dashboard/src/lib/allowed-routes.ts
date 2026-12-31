  // Only explicitly approved backend routes and methods are accessible.
 export  const ALLOWED_ROUTES = [
    { method: "GET", pattern: /^api\/employees(?:\/\d+)?$/ },
    { method: "POST", pattern: /^api\/employees$/ },
    { method: "PUT", pattern: /^api\/employees\/\d+$/ },
    { method: "PATCH", pattern: /^api\/employees\/\d+$/ },
    { method: "DELETE", pattern: /^api\/employees\/\d+$/ },

    { method: "GET", pattern: /^api\/departments(?:\/\d+)?$/ },
  ];
