package th.ac.ku.kps.eng.cpe.soa.service;

import javax.jws.WebMethod;
import javax.jws.WebService;

@WebService(
	    name = "UnitConversionImpl",
	    targetNamespace = "http://impl.service.soa.cpe.eng.kps.ku.ac.th/"
	)
public interface UnitConversion {

    @WebMethod double c2f(double degrees);
    @WebMethod double cm2in(double cm);
    @WebMethod double f2c(double degrees);
    @WebMethod double in2cm(double in);

}