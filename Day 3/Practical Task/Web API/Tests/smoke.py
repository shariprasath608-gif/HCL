import base64
import json
import os
import secrets
import sys
import urllib.error
import urllib.parse
import urllib.request

base = os.environ.get("TEST_API_URL", "https://localhost:7243").rstrip("/")
admin_email = os.environ["TEST_ADMIN_EMAIL"]
admin_password = os.environ["TEST_ADMIN_PASSWORD"]
email = f"day3-{secrets.token_hex(5)}@example.com"
password = secrets.token_urlsafe(18) + "Aa1!"
checks = []

def call(method, path, expected, body=None, token=None, label=None):
    data = None if body is None else json.dumps(body).encode()
    headers = {"Accept": "application/json"}
    if data is not None:
        headers["Content-Type"] = "application/json"
    if token:
        headers["Authorization"] = "Bearer " + token
    request = urllib.request.Request(base + path, data=data, headers=headers, method=method)
    try:
        with urllib.request.urlopen(request, timeout=15) as response:
            status, payload = response.status, response.read()
    except urllib.error.HTTPError as error:
        status, payload = error.code, error.read()
    name = label or f"{method} {path.split('?')[0]}"
    assert status == expected, f"{name}: expected {expected}, received {status}: {payload[:250]!r}"
    checks.append(name)
    print(f"PASS {status} {name}", flush=True)
    return json.loads(payload) if payload else None

def auth(path, body, expected=200, label=None):
    return call("POST", "/api/auth/" + path, expected, body, label=label)

call("GET", "/api/products", 401, label="Missing JWT")
auth("register", {"email":"not-an-email","password":"weak"}, 400, "Validation errors")
auth("register", {"email":email,"password":password}, 201, "Register User")
auth("register", {"email":email,"password":password}, 409, "Duplicate registration")
auth("login", {"email":email,"password":"WrongPassword1!"}, 401, "Wrong password")
user = auth("login", {"email":email,"password":password}, label="User login")
admin = auth("login", {"email":admin_email,"password":admin_password}, label="Admin login")
u, a = user["accessToken"], admin["accessToken"]
call("GET", "/api/access/user", 200, token=u, label="User endpoint")
call("GET", "/api/access/admin", 403, token=u, label="User forbidden on Admin endpoint")
call("GET", "/api/access/admin", 200, token=a, label="Admin endpoint")
call("GET", "/api/access/user", 403, token=a, label="Admin forbidden on User-only endpoint")
parts = u.split(".")
parts[2] = ("A" if parts[2][0] != "A" else "B") + parts[2][1:]
call("GET", "/api/products", 401, token=".".join(parts), label="Tampered JWT rejected")
categories = call("GET", "/api/products/categories", 200, token=u, label="GET categories")
assert len(categories) >= 2
call("GET", "/api/products", 200, token=u, label="GET all products")
item = {"name":"Rice", "price":80, "stock":25, "categoryId":1}
call("POST", "/api/products", 403, item, u, "User cannot create")
call("POST", "/api/products", 400, dict(item, price=-1), a, "Price validation")
call("POST", "/api/products", 400, dict(item, categoryId=999999), a, "Missing category")
created = call("POST", "/api/products", 201, item, a, "CREATE product (SQL Server)")
product_id = created["id"]
route = f"/api/products/{product_id}"
fetched = call("GET", route, 200, token=u, label="READ product")
assert fetched["name"] == "Rice" and fetched["price"] == 80
assert len(base64.b64decode(fetched["rowVersion"])) == 8
update = dict(item, price=85, rowVersion=fetched["rowVersion"])
updated = call("PUT", route, 200, update, a, "UPDATE product")
assert updated["price"] == 85 and updated["rowVersion"] != fetched["rowVersion"]
call("PUT", route, 409, update, a, "Stale rowversion rejected")
query = urllib.parse.urlencode({"rowVersion":fetched["rowVersion"]})
call("DELETE", route+"?"+query, 409, token=a, label="Stale delete rejected")
query = urllib.parse.urlencode({"rowVersion":updated["rowVersion"]})
call("DELETE", route+"?"+query, 403, token=u, label="User cannot delete")
call("DELETE", route+"?"+query, 204, token=a, label="DELETE product")
call("GET", route, 404, token=u, label="Deleted product not found")
rotated = auth("refresh", {"refreshToken":user["refreshToken"]}, label="Refresh rotates")
assert rotated["refreshToken"] != user["refreshToken"]
call("GET","/api/access/user",200,token=rotated["accessToken"],label="Refreshed JWT works")
auth("refresh", {"refreshToken":user["refreshToken"]}, 401, "Replay rejected")
auth("refresh", {"refreshToken":rotated["refreshToken"]}, 401, "Replayed family revoked")
new_login = auth("login", {"email":email,"password":password}, label="Login again")
auth("logout", {"refreshToken":new_login["refreshToken"]}, 204, "Logout revokes refresh")
auth("refresh", {"refreshToken":new_login["refreshToken"]}, 401, "Logged-out token rejected")
print(f"All {len(checks)} API checks passed.")
