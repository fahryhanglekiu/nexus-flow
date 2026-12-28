namespace nexus_flow.Exceptions;

// 404 Not Found (e.g. Warehouse, Product, User, or Order not found)
public class NotFoundException (string message) : Exception(message);

// 409 Conflict (e.g. Email/SKU/Code duplicate, or concurrency conflict)
public class ConflictException (string message) : Exception(message);

// 422 Unprocessable Entity (e.g. insufficient stock, insufficient credit balance, illegal status order transition)
public class BusinessRuleException(string message) : Exception(message);

// 403 Forbidden (e.g. Customer try access/cancel other's order(s))
public class ForbiddenException(string message) : Exception(message); 