import socket, struct, time

s = socket.create_connection(("127.0.0.1", 6380))
s.sendall(b"*1\r\n$4\r\nPING\r\n")
#time.sleep(0.5)  # give the server time to reply

# SO_LINGER on with timeout 0 → close() sends RST instead of FIN
#s.setsockopt(socket.SOL_SOCKET, socket.SO_LINGER, struct.pack("ii", 1, 0))
s.close()